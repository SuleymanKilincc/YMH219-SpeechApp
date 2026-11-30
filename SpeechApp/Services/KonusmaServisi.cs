using System.Speech.Synthesis;

namespace SpeechApp.Services
{
    /// <summary>
    /// Text-to-Speech: yazıyı sesli okur. System.Speech'in SpeechSynthesizer sınıfını sarar.
    /// Sentezleyici olaylarını (başladı, kelime okunuyor, bitti) farklı bir iş parçacığında
    /// tetikler; bu sınıf onları arayüz iş parçacığına geri taşıyarak forma verir.
    /// </summary>
    public class KonusmaServisi : IDisposable
    {
        private readonly SpeechSynthesizer _sentezleyici = new();

        // Servis arayüz iş parçacığında oluşturulur; olayları buraya geri göndermek için saklıyoruz.
        private readonly SynchronizationContext? _arayuz = SynchronizationContext.Current;
        private bool _kapandi;

        /// <summary>Bilgisayarda yüklü ve etkin seslerin adları.</summary>
        public IReadOnlyList<string> Sesler { get; }

        public bool Konusuyor { get; private set; }
        public bool Duraklatildi { get; private set; }

        /// <summary>Başladı / duraklatıldı / devam etti / bitti.</summary>
        public event EventHandler? DurumDegisti;

        /// <summary>Şu an okunan kelimenin metindeki konumu ve uzunluğu (vurgulamak için).</summary>
        public event EventHandler<(int Konum, int Uzunluk)>? KelimeOkunuyor;

        /// <summary>Okuma tamamlandı. Argüman: kullanıcı durdurduysa true.</summary>
        public event EventHandler<bool>? Bitti;

        /// <summary>Okuma sırasında bir hata oluştu (ör. ses çıkış aygıtı koptu). Argüman: hata mesajı.</summary>
        public event EventHandler<string>? HataOlustu;

        public KonusmaServisi()
        {
            Sesler = _sentezleyici.GetInstalledVoices()
                                  .Where(v => v.Enabled)
                                  .Select(v => v.VoiceInfo.Name ?? string.Empty)
                                  .Where(ad => ad.Length > 0)
                                  .ToList();

            _sentezleyici.SpeakProgress += (_, e) =>
                Arayuze(() => KelimeOkunuyor?.Invoke(this, (e.CharacterPosition, e.CharacterCount)));

            _sentezleyici.SpeakCompleted += (_, e) => Arayuze(() =>
            {
                Konusuyor = false;
                Duraklatildi = false;
                Bitti?.Invoke(this, e.Cancelled);
                DurumDegisti?.Invoke(this, EventArgs.Empty);

                // Kullanıcı "Durdur"a bastığında kütüphane Error alanına bir OperationCanceledException
                // koyar; bu gerçek bir hata değildir, o yüzden iptal edilmişse bildirmiyoruz.
                // Hata olayı en sona bırakıldı: formun açacağı hata penceresi durum güncellemesini engellemesin.
                if (e.Error != null && !e.Cancelled)
                {
                    HataOlustu?.Invoke(this, $"Seslendirme sırasında hata oluştu: {e.Error.Message}");
                }
            });
        }

        // ---------------------------------------------------------------
        // Ayarlar
        // ---------------------------------------------------------------

        public string? SeciliSes => _sentezleyici.Voice?.Name;

        /// <summary>Seçili sesin dili, ör. "en-US" veya "tr-TR".</summary>
        public string SeciliSesDili => _sentezleyici.Voice?.Culture?.Name ?? "";

        public bool SeciliSesTurkce =>
            _sentezleyici.Voice?.Culture?.TwoLetterISOLanguageName == "tr";

        /// <summary>Konuşma hızı: -10 (çok yavaş) ile +10 (çok hızlı) arası, 0 normal.</summary>
        public int Hiz
        {
            get => _sentezleyici.Rate;
            set => _sentezleyici.Rate = Math.Clamp(value, -10, 10);
        }

        /// <summary>Ses seviyesi: 0 ile 100 arası.</summary>
        public int SesSeviyesi
        {
            get => _sentezleyici.Volume;
            set => _sentezleyici.Volume = Math.Clamp(value, 0, 100);
        }

        public void SesSec(string ad)
        {
            try
            {
                _sentezleyici.SelectVoice(ad);
            }
            catch (ArgumentException ex)
            {
                throw new SesHatasi($"\"{ad}\" sesi seçilemedi.", ex);
            }
        }

        // ---------------------------------------------------------------
        // Okuma kontrolü
        // ---------------------------------------------------------------

        public void Oku(string metin)
        {
            if (Sesler.Count == 0)
            {
                throw new SesHatasi("Bilgisayarda yüklü bir seslendirme sesi bulunamadı.\n" +
                                    "Windows Ayarları → Zaman ve dil → Konuşma bölümünden ses ekleyebilirsiniz.");
            }
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new SesHatasi("Okutulacak bir metin yazın.");
            }
            if (Konusuyor)
            {
                return;
            }

            try
            {
                _sentezleyici.SpeakAsync(metin);
            }
            catch (InvalidOperationException ex)
            {
                throw new SesHatasi("Ses çıkış aygıtı kullanılamıyor. " +
                                    "Hoparlör veya kulaklığınızın bağlı ve açık olduğundan emin olun.", ex);
            }

            Konusuyor = true;
            Duraklatildi = false;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Okuyorsa duraklatır, duraklatılmışsa devam ettirir.</summary>
        public void DuraklatDevamEt()
        {
            if (!Konusuyor)
            {
                return;
            }

            if (Duraklatildi)
                _sentezleyici.Resume();
            else
                _sentezleyici.Pause();

            Duraklatildi = !Duraklatildi;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Okumayı tamamen bırakır (Bitti olayı "iptal edildi" ile tetiklenir).</summary>
        public void Durdur()
        {
            if (!Konusuyor)
            {
                return;
            }
            if (Duraklatildi)
            {
                _sentezleyici.Resume();   // duraklatılmış sentezleyiciyi önce uyandır
            }
            _sentezleyici.SpeakAsyncCancelAll();
        }

        // ---------------------------------------------------------------

        private void Arayuze(Action islem)
        {
            if (_kapandi)
            {
                return;
            }
            if (_arayuz != null)
                _arayuz.Post(_ => { if (!_kapandi) islem(); }, null);
            else
                islem();
        }

        public void Dispose()
        {
            _kapandi = true;
            _sentezleyici.SpeakAsyncCancelAll();
            _sentezleyici.Dispose();
        }
    }
}

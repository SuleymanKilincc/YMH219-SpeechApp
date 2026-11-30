using System.Speech.Recognition;
using SpeechApp.Models;

namespace SpeechApp.Services
{
    /// <summary>
    /// Speech-to-Text: mikrofondan (veya bir WAV dosyasından) gelen konuşmayı metne çevirir.
    /// System.Speech'in SpeechRecognitionEngine sınıfını sarar. Motor olaylarını farklı bir
    /// iş parçacığında tetikler; bu sınıf onları arayüz iş parçacığına geri taşır.
    /// </summary>
    public class DinlemeServisi : IDisposable
    {
        private SpeechRecognitionEngine? _motor;
        private readonly SynchronizationContext? _arayuz = SynchronizationContext.Current;
        private bool _kapandi;

        /// <summary>Bilgisayarda yüklü konuşma tanıma dilleri (genelde en az İngilizce).</summary>
        public IReadOnlyList<RecognizerInfo> Tanimaciklar { get; }

        public bool Dinliyor { get; private set; }

        /// <summary>Motor bir ifade tanıdı.</summary>
        public event EventHandler<TanimaSonucu>? SonucAlindi;

        /// <summary>Motorun şu an tahmin ettiği, henüz kesinleşmemiş metin.</summary>
        public event EventHandler<string>? AnlikMetin;

        /// <summary>Mikrofon ses seviyesi (0-100); seviye çubuğunu çizmek için.</summary>
        public event EventHandler<int>? SesSeviyesiDegisti;

        public event EventHandler? DurumDegisti;

        /// <summary>Dinleme bitti. Argüman: bir hata yüzünden bittiyse mesajı, normal bittiyse null.</summary>
        public event EventHandler<string?>? Bitti;

        public DinlemeServisi()
        {
            Tanimaciklar = SpeechRecognitionEngine.InstalledRecognizers().ToList();
        }

        // ---------------------------------------------------------------
        // Başlatma
        // ---------------------------------------------------------------

        public void MikrofonlaBaslat(RecognizerInfo dil)
        {
            Baslat(dil, "Mikrofon", motor =>
            {
                try
                {
                    motor.SetInputToDefaultAudioDevice();
                }
                catch (InvalidOperationException ex)
                {
                    throw new SesHatasi("Mikrofon bulunamadı veya kullanılamıyor.\n" +
                                        "Bir mikrofonun takılı olduğundan ve Windows Ayarları → Gizlilik → Mikrofon " +
                                        "bölümünde masaüstü uygulamalarına izin verildiğinden emin olun.", ex);
                }
            });
        }

        public void DosyadanBaslat(RecognizerInfo dil, string wavDosyasi)
        {
            Baslat(dil, "Dosya", motor =>
            {
                try
                {
                    motor.SetInputToWaveFile(wavDosyasi);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException
                                              or InvalidOperationException or ArgumentException)
                {
                    throw new SesHatasi($"Ses dosyası açılamadı. Geçerli bir .wav dosyası seçin.\n({ex.Message})", ex);
                }
            });
        }

        private void Baslat(RecognizerInfo dil, string kaynak, Action<SpeechRecognitionEngine> girisiAyarla)
        {
            if (Dinliyor)
            {
                return;
            }

            var motor = new SpeechRecognitionEngine(dil);
            try
            {
                motor.LoadGrammar(new DictationGrammar());   // serbest konuşma (dikte) modu
                girisiAyarla(motor);
            }
            catch
            {
                motor.Dispose();
                throw;
            }

            motor.SpeechRecognized += (_, e) =>
            {
                var sonuc = new TanimaSonucu(DateTime.Now, e.Result.Text, e.Result.Confidence, kaynak);
                Arayuze(() => SonucAlindi?.Invoke(this, sonuc));
            };
            motor.SpeechHypothesized += (_, e) =>
            {
                string metin = e.Result.Text;
                Arayuze(() => AnlikMetin?.Invoke(this, metin));
            };
            motor.AudioLevelUpdated += (_, e) =>
            {
                int seviye = e.AudioLevel;
                Arayuze(() => SesSeviyesiDegisti?.Invoke(this, seviye));
            };
            motor.RecognizeCompleted += (_, e) =>
            {
                string? hata = e.Error?.Message;
                Arayuze(() => Tamamlandi(hata));
            };

            _motor = motor;
            Dinliyor = true;
            try
            {
                motor.RecognizeAsync(RecognizeMode.Multiple);   // durdurulana kadar sürekli tanı
            }
            catch (InvalidOperationException ex)
            {
                Kapat();
                throw new SesHatasi("Konuşma tanıma başlatılamadı.", ex);
            }
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Dinlemeyi durdurur; o an tanınmakta olan ifade tamamlanır, sonra Bitti tetiklenir.</summary>
        public void Durdur()
        {
            _motor?.RecognizeAsyncStop();
        }

        // ---------------------------------------------------------------

        private void Tamamlandi(string? hata)
        {
            if (_kapandi)
            {
                return;
            }
            Kapat();
            Bitti?.Invoke(this, hata);
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        private void Kapat()
        {
            Dinliyor = false;
            _motor?.Dispose();
            _motor = null;
        }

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
            Kapat();
        }
    }
}

using SpeechApp.Models;
using SpeechApp.Services;

namespace SpeechApp
{
    /// <summary>
    /// "Metni Seslendir" bölümü. Kendi kendine yeten bir UserControl: metin alanı, ses/hız/seviye ayarları
    /// ve Başlat / Duraklat / Durdur / Temizle butonları burada. Asıl seslendirme işini KonusmaServisi yapar.
    /// Durumu değişince DurumDegisti olayını tetikler; ana form buna bakarak göstergeyi günceller.
    /// </summary>
    public partial class SeslendirmePaneli : UserControl
    {
        private KonusmaServisi? _servis;

        // Önceki kelimenin vurgusunu geri almak için son vurgulanan aralık.
        private int _oncekiKonum;
        private int _oncekiUzunluk;

        public IslemDurumu Durum { get; private set; } = IslemDurumu.Bosta;

        /// <summary>Okuma başladı / duraklatıldı / devam etti / bitti.</summary>
        public event EventHandler? DurumDegisti;

        /// <summary>Durum çubuğunda gösterilecek kısa bilgi (yüklü sesler).</summary>
        public string OzetBilgi => _servis == null
            ? ""
            : _servis.Sesler.Count == 0
                ? "Yüklü ses yok"
                : $"Yüklü ses: {string.Join(", ", _servis.Sesler)}";

        public SeslendirmePaneli()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
            {
                return;   // Visual Studio tasarım ekranında ses motorunu başlatma
            }

            _servis = new KonusmaServisi();
            _servis.DurumDegisti += (_, _) => DurumuGuncelle();
            _servis.KelimeOkunuyor += Servis_KelimeOkunuyor;
            _servis.HataOlustu += (_, mesaj) =>
                MessageBox.Show(mesaj, "Seslendirme", MessageBoxButtons.OK, MessageBoxIcon.Error);

            SesleriDoldur();
            DurumuGuncelle();
        }

        /// <summary>Form kapanırken çağrılır: okumayı durdurur ve kaynakları bırakır.</summary>
        public void Kapat()
        {
            _servis?.Dispose();
            _servis = null;
        }

        // ---------------------------------------------------------------
        // Butonlar
        // ---------------------------------------------------------------

        private void btnOku_Click(object sender, EventArgs e)
        {
            try
            {
                _servis?.Oku(rtbOkunacak.Text);
            }
            catch (SesHatasi ex)
            {
                MessageBox.Show(ex.Message, "Seslendirme", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            _servis?.DuraklatDevamEt();
        }

        private void btnOkumayiDurdur_Click(object sender, EventArgs e)
        {
            _servis?.Durdur();
        }

        private void btnMetniTemizle_Click(object sender, EventArgs e)
        {
            _servis?.Durdur();
            rtbOkunacak.Clear();
            rtbOkunacak.Focus();
        }

        // ---------------------------------------------------------------
        // Ayarlar
        // ---------------------------------------------------------------

        private void cmbSes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_servis == null || cmbSes.SelectedItem is not string ad)
            {
                return;
            }
            try
            {
                _servis.SesSec(ad);
            }
            catch (SesHatasi ex)
            {
                MessageBox.Show(ex.Message, "Ses seçimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UyariyiGuncelle();
        }

        private void tbHiz_ValueChanged(object sender, EventArgs e)
        {
            if (_servis != null) _servis.Hiz = tbHiz.Value;
            lblHiz.Text = tbHiz.Value.ToString("+0;-0;0");
        }

        private void tbSeviye_ValueChanged(object sender, EventArgs e)
        {
            if (_servis != null) _servis.SesSeviyesi = tbSeviye.Value;
            lblSeviye.Text = $"%{tbSeviye.Value}";
        }

        private void rtbOkunacak_TextChanged(object sender, EventArgs e)
        {
            UyariyiGuncelle();
        }

        private void SesleriDoldur()
        {
            if (_servis == null) return;

            cmbSes.Items.Clear();
            if (_servis.Sesler.Count == 0)
            {
                cmbSes.Enabled = false;
                UyariGoster("Bilgisayarda yüklü bir seslendirme sesi bulunamadı. " +
                            "Windows Ayarları → Zaman ve dil → Konuşma bölümünden ses ekleyebilirsiniz.");
                return;
            }

            foreach (string ses in _servis.Sesler)
            {
                cmbSes.Items.Add(ses);
            }
            cmbSes.SelectedItem = _servis.SeciliSes ?? _servis.Sesler[0];
        }

        /// <summary>
        /// Metinde Türkçe'ye özgü harfler var ama seçili ses Türkçe değilse kullanıcıyı uyarır:
        /// İngilizce bir ses Türkçe metni yanlış telaffuz eder.
        /// </summary>
        private void UyariyiGuncelle()
        {
            if (_servis == null || _servis.Sesler.Count == 0) return;

            bool turkceMetin = rtbOkunacak.Text.IndexOfAny("çğıöşüÇĞİÖŞÜ".ToCharArray()) >= 0;
            if (turkceMetin && !_servis.SeciliSesTurkce)
            {
                UyariGoster($"Seçili ses ({_servis.SeciliSesDili}) Türkçe değil; Türkçe karakterler ve kelimeler " +
                            "yanlış telaffuz edilebilir. Türkçe okutmak için Windows'a Türkçe bir ses eklenebilir.");
            }
            else
            {
                lblUyari.Visible = false;
            }
        }

        private void UyariGoster(string metin)
        {
            lblUyari.Text = metin;
            lblUyari.Visible = true;
        }

        // ---------------------------------------------------------------
        // Servis → ekran
        // ---------------------------------------------------------------

        private void DurumuGuncelle()
        {
            if (_servis == null) return;

            bool konusuyor = _servis.Konusuyor;
            bool sesVar = _servis.Sesler.Count > 0;

            Durum = !konusuyor
                ? IslemDurumu.Bosta
                : _servis.Duraklatildi ? IslemDurumu.Duraklatildi : IslemDurumu.Seslendiriyor;

            btnOku.Enabled = !konusuyor && sesVar;
            btnDuraklat.Enabled = konusuyor;
            btnDuraklat.Text = _servis.Duraklatildi ? "Devam Et" : "Duraklat";
            btnOkumayiDurdur.Enabled = konusuyor;
            cmbSes.Enabled = !konusuyor && sesVar;
            rtbOkunacak.ReadOnly = konusuyor;   // okurken metin değiştirilemez (konumlar kayardı)

            if (!konusuyor)
            {
                VurguyuTemizle();
                TumVurguyuTemizle();
            }
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Okunan kelimeyi sarı arka planla işaretler (SpeakProgress olayı).</summary>
        private void Servis_KelimeOkunuyor(object? sender, (int Konum, int Uzunluk) kelime)
        {
            VurguyuTemizle();
            if (kelime.Konum < 0 || kelime.Konum + kelime.Uzunluk > rtbOkunacak.TextLength)
            {
                return;
            }
            rtbOkunacak.Select(kelime.Konum, kelime.Uzunluk);
            rtbOkunacak.SelectionBackColor = Color.Gold;
            rtbOkunacak.Select(kelime.Konum + kelime.Uzunluk, 0);
            _oncekiKonum = kelime.Konum;
            _oncekiUzunluk = kelime.Uzunluk;
        }

        /// <summary>Metnin tamamındaki arka plan vurgusunu siler (okuma bitince bir kez çağrılır).</summary>
        private void TumVurguyuTemizle()
        {
            if (rtbOkunacak.TextLength == 0) return;
            rtbOkunacak.SelectAll();
            rtbOkunacak.SelectionBackColor = Color.White;
            rtbOkunacak.Select(rtbOkunacak.TextLength, 0);
        }

        private void VurguyuTemizle()
        {
            if (_oncekiUzunluk > 0 && _oncekiKonum + _oncekiUzunluk <= rtbOkunacak.TextLength)
            {
                rtbOkunacak.Select(_oncekiKonum, _oncekiUzunluk);
                rtbOkunacak.SelectionBackColor = Color.White;
                rtbOkunacak.Select(rtbOkunacak.TextLength, 0);
            }
            _oncekiUzunluk = 0;
        }
    }
}

using System.Speech.Recognition;
using SpeechApp.Models;
using SpeechApp.Services;

namespace SpeechApp
{
    /// <summary>
    /// "Konuşmayı Metne Çevir" bölümü. Mikrofondan (veya bir WAV dosyasından) gelen konuşmayı
    /// metin alanına aktarır, her ifadeyi zaman ve güven oranıyla listeler. Asıl tanıma işini
    /// DinlemeServisi yapar; bu panel yalnızca ekranı yönetir ve hataları kullanıcıya bildirir.
    /// </summary>
    public partial class DinlemePaneli : UserControl
    {
        private DinlemeServisi? _servis;
        private readonly List<TanimaSonucu> _sonuclar = new();
        private bool _dosyaModu;

        public IslemDurumu Durum { get; private set; } = IslemDurumu.Bosta;

        public event EventHandler? DurumDegisti;

        /// <summary>Durum çubuğunda gösterilecek kısa bilgi (yüklü tanıma dilleri).</summary>
        public string OzetBilgi => _servis == null
            ? ""
            : _servis.Tanimaciklar.Count == 0
                ? "Yüklü tanıma dili yok"
                : $"Tanıma dili: {string.Join(", ", _servis.Tanimaciklar.Select(t => t.Culture.Name))}";

        /// <summary>Tanıma dili ComboBox'ında gösterilecek öğe (RecognizerInfo'yu okunur adla sarar).</summary>
        private sealed record DilSecenegi(RecognizerInfo Bilgi)
        {
            public override string ToString() => $"{Bilgi.Culture.DisplayName} ({Bilgi.Culture.Name})";
        }

        public DinlemePaneli()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
            {
                return;   // Visual Studio tasarım ekranında tanıma motorunu başlatma
            }

            _servis = new DinlemeServisi();
            _servis.SonucAlindi += Servis_SonucAlindi;
            _servis.AnlikMetin += (_, metin) => lblAnlik.Text = $"Anlık tahmin: {metin} …";
            _servis.SesSeviyesiDegisti += (_, seviye) => pbSeviye.Value = Math.Clamp(seviye, 0, 100);
            _servis.Bitti += Servis_Bitti;
            _servis.DurumDegisti += (_, _) => DurumuGuncelle();

            DilleriDoldur();
            DurumuGuncelle();
        }

        /// <summary>Form kapanırken çağrılır: dinlemeyi bırakır ve kaynakları serbest bırakır.</summary>
        public void Kapat()
        {
            _servis?.Dispose();
            _servis = null;
        }

        // ---------------------------------------------------------------
        // Butonlar
        // ---------------------------------------------------------------

        private void btnDinle_Click(object sender, EventArgs e)
        {
            if (_servis == null || cmbDil.SelectedItem is not DilSecenegi dil)
            {
                return;
            }
            try
            {
                _dosyaModu = false;
                _servis.MikrofonlaBaslat(dil.Bilgi);
                lblAnlik.Text = "Dinleniyor… mikrofona konuşun.";
            }
            catch (SesHatasi ex)
            {
                MessageBox.Show(ex.Message, "Mikrofon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
        {
            _servis?.Durdur();
        }

        private void btnDosyadanCevir_Click(object sender, EventArgs e)
        {
            if (_servis == null || cmbDil.SelectedItem is not DilSecenegi dil)
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Metne çevrilecek ses dosyasını seçin",
                Filter = "WAV ses dosyası (*.wav)|*.wav"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                _dosyaModu = true;
                _servis.DosyadanBaslat(dil.Bilgi, dialog.FileName);
                lblAnlik.Text = "Ses dosyası metne çevriliyor…";
            }
            catch (SesHatasi ex)
            {
                _dosyaModu = false;
                MessageBox.Show(ex.Message, "Ses dosyası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSonuclariTemizle_Click(object sender, EventArgs e)
        {
            _servis?.Durdur();
            _sonuclar.Clear();
            lvSonuclar.Items.Clear();
            rtbTanima.Clear();
            lblAnlik.Text = "";
        }

        private void btnTxtKaydet_Click(object sender, EventArgs e)
        {
            if (_sonuclar.Count == 0 && string.IsNullOrWhiteSpace(rtbTanima.Text))
            {
                MessageBox.Show("Kaydedilecek metin yok. Önce konuşun veya bir ses dosyası çevirin.",
                    "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Metni .txt olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"konusma-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                using var yazici = new StreamWriter(dialog.FileName, append: false);
                yazici.WriteLine("YMH219 Konuşmadan Metne — çıktı dosyası");
                yazici.WriteLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                yazici.WriteLine(new string('-', 50));
                yazici.WriteLine(rtbTanima.Text.Trim());
                yazici.WriteLine();
                yazici.WriteLine("Zaman damgalı ifadeler:");
                foreach (TanimaSonucu sonuc in _sonuclar)
                {
                    yazici.WriteLine(sonuc);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------------------
        // Servis → ekran
        // ---------------------------------------------------------------

        private void Servis_SonucAlindi(object? sender, TanimaSonucu sonuc)
        {
            _sonuclar.Add(sonuc);
            rtbTanima.AppendText(sonuc.Metin + " ");
            rtbTanima.ScrollToCaret();

            var satir = new ListViewItem(sonuc.Zaman.ToString("HH:mm:ss"));
            satir.SubItems.Add(sonuc.GuvenYuzdesi);
            satir.SubItems.Add(sonuc.Metin);
            lvSonuclar.Items.Add(satir);
            lvSonuclar.EnsureVisible(lvSonuclar.Items.Count - 1);

            lblAnlik.Text = "";
        }

        private void Servis_Bitti(object? sender, string? hata)
        {
            pbSeviye.Value = 0;
            lblAnlik.Text = "";
            _dosyaModu = false;
            if (hata != null)
            {
                MessageBox.Show($"Konuşma tanıma sırasında hata oluştu:\n{hata}", "Dinleme",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DurumuGuncelle()
        {
            if (_servis == null) return;

            bool dinliyor = _servis.Dinliyor;
            bool dilVar = _servis.Tanimaciklar.Count > 0;

            Durum = !dinliyor
                ? IslemDurumu.Bosta
                : _dosyaModu ? IslemDurumu.DosyaCeviriyor : IslemDurumu.Dinliyor;

            btnDinle.Enabled = !dinliyor && dilVar;
            btnDosyadanCevir.Enabled = !dinliyor && dilVar;
            btnDinlemeyiDurdur.Enabled = dinliyor;
            cmbDil.Enabled = !dinliyor && dilVar;
            rtbTanima.ReadOnly = dinliyor;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        private void DilleriDoldur()
        {
            if (_servis == null) return;

            cmbDil.Items.Clear();
            if (_servis.Tanimaciklar.Count == 0)
            {
                lblNot.Text = "Bilgisayarda yüklü bir konuşma tanıma dili bulunamadı. " +
                              "Windows Ayarları → Zaman ve dil → Dil ve bölge bölümünden bir dil (konuşma özelliğiyle) ekleyin.";
                lblNot.Visible = true;
                return;
            }

            foreach (RecognizerInfo bilgi in _servis.Tanimaciklar)
            {
                cmbDil.Items.Add(new DilSecenegi(bilgi));
            }
            cmbDil.SelectedIndex = 0;

            // Yalnızca Türkçe olmayan diller yüklüyse kullanıcıyı önceden bilgilendir.
            bool turkceVar = _servis.Tanimaciklar.Any(t => t.Culture.TwoLetterISOLanguageName == "tr");
            if (!turkceVar)
            {
                lblNot.Text = "Not: Bu bilgisayarda Türkçe konuşma tanıma yüklü değil; yüklü dil(ler) için konuşun. " +
                              "Türkçe için Windows'a Türkçe dil paketi (konuşma) eklenebilir.";
                lblNot.Visible = true;
            }
        }
    }
}

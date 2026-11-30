using SpeechApp.Models;

namespace SpeechApp
{
    /// <summary>
    /// Ana pencere. Soldaki seslendirme (Text-to-Speech) ve sağdaki dinleme (Speech-to-Text)
    /// panellerini barındırır. İki panel de durumları değişince DurumDegisti olayını tetikler;
    /// form bu olaya bakarak (1) üstteki büyük göstergeyi günceller, (2) aynı anda yalnızca
    /// bir işlemin çalışmasını sağlar: hoparlörden çıkan ses mikrofona karışmasın diye
    /// biri çalışırken diğeri devre dışı bırakılır.
    /// </summary>
    public partial class SesFormu : Form
    {
        public SesFormu()
        {
            InitializeComponent();

            // Paneller yüklenirken (kendi Load'larında) tetikledikleri olayı da yakalamak için
            // abonelik, formun Load'unu beklemeden yapıcıda yapılır.
            seslendirmePaneli.DurumDegisti += Paneller_DurumDegisti;
        }

        private void SesFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            seslendirmePaneli.Kapat();
        }

        private void Paneller_DurumDegisti(object? sender, EventArgs e)
        {
            IslemDurumu okuma = seslendirmePaneli.Durum;
            IslemDurumu dinleme = IslemDurumu.Bosta;   // dinleme bölümü sonraki modülde eklenecek

            GostergeyiGuncelle(okuma, dinleme);
            lblBilgi.Text = seslendirmePaneli.OzetBilgi;
        }

        /// <summary>Üstteki büyük şeritte şu an hangi işlemin aktif olduğunu renkli olarak yazar.</summary>
        private void GostergeyiGuncelle(IslemDurumu okuma, IslemDurumu dinleme)
        {
            (string metin, Color renk) = (okuma, dinleme) switch
            {
                (IslemDurumu.Seslendiriyor, _) => ("●  SESLENDİRİLİYOR — metin okunuyor", Color.SeaGreen),
                (IslemDurumu.Duraklatildi, _) => ("●  DURAKLATILDI — devam etmek için \"Devam Et\"e basın", Color.DarkOrange),
                (_, IslemDurumu.Dinliyor) => ("●  DİNLENİYOR — mikrofona konuşun", Color.Firebrick),
                (_, IslemDurumu.DosyaCeviriyor) => ("●  SES DOSYASI METNE ÇEVRİLİYOR", Color.SteelBlue),
                _ => ("■  Hazır — bir işlem seçin", Color.DimGray)
            };

            lblGosterge.Text = metin;
            lblGosterge.BackColor = renk;
        }
    }
}

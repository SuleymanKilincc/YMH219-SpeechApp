namespace SpeechApp.Models
{
    /// <summary>Uygulamanın o an ne yaptığı; arayüzdeki gösterge bunu açıkça yazar.</summary>
    public enum IslemDurumu
    {
        Bosta,
        Seslendiriyor,     // Text-to-Speech: metin okunuyor
        Duraklatildi,      // Text-to-Speech: okuma duraklatıldı
        Dinliyor,          // Speech-to-Text: mikrofon dinleniyor
        DosyaCeviriyor     // Speech-to-Text: ses dosyası metne çevriliyor
    }
}

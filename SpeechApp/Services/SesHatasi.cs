namespace SpeechApp.Services
{
    /// <summary>
    /// Kullanıcıya olduğu gibi gösterilebilecek ses / konuşma hatası
    /// (mikrofon yok, ses yüklü değil, dosya açılamıyor gibi).
    /// Servisler teknik istisnaları yakalayıp bunu fırlatır; form yalnızca bunu yakalar.
    /// </summary>
    public class SesHatasi : Exception
    {
        public SesHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }
}

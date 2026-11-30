namespace SpeechApp.Models
{
    /// <summary>Konuşma tanıma motorunun tanıdığı tek bir cümle / ifade.</summary>
    public class TanimaSonucu
    {
        public DateTime Zaman { get; }
        public string Metin { get; }

        /// <summary>Motorun kendi tanımasından ne kadar emin olduğu (0 ile 1 arası).</summary>
        public float Guven { get; }

        /// <summary>"Mikrofon" veya "Dosya".</summary>
        public string Kaynak { get; }

        public TanimaSonucu(DateTime zaman, string metin, float guven, string kaynak)
        {
            Zaman = zaman;
            Metin = metin;
            Guven = guven;
            Kaynak = kaynak;
        }

        public string GuvenYuzdesi => $"%{Guven * 100:0}";

        /// <summary>.txt dosyasına yazılan satır biçimi.</summary>
        public override string ToString() => $"[{Zaman:HH:mm:ss}] ({GuvenYuzdesi}) {Metin}";
    }
}

namespace YMH219_SpeechApp
{
    // Konuşma tanıma sonucunu zaman damgası ve güven değeriyle tutar
    public class TanimaKaydi
    {
        public DateTime Zaman { get; }
        public string Metin { get; }
        public float Guven { get; } // 0 ile 1 arası

        public TanimaKaydi(string metin, float guven)
        {
            Zaman = DateTime.Now;
            Metin = metin;
            Guven = guven;
        }

        public string GuvenYuzde => $"%{Guven * 100:0}";

        public override string ToString()
        {
            return $"[{Zaman:dd.MM.yyyy HH:mm:ss}] {Metin} (Güven: {GuvenYuzde})";
        }
    }
}
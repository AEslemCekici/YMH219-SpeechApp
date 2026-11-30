using System.Speech.Synthesis;

namespace YMH219_SpeechApp
{
    public enum OkumaDurumu { Hazir, Okunuyor, Duraklatildi }

    // Text-to-Speech işlemlerini yöneten sınıf
    public class MetinOkuyucu : IDisposable
    {
        private readonly SpeechSynthesizer sentezleyici = new SpeechSynthesizer();
        private Prompt? aktifIstem;

        public OkumaDurumu Durum { get; private set; } = OkumaDurumu.Hazir;

        public event EventHandler? DurumDegisti;
        public event EventHandler<SpeakProgressEventArgs>? KelimeOkunuyor;

        public MetinOkuyucu()
        {
            sentezleyici.SetOutputToDefaultAudioDevice();

            sentezleyici.SpeakProgress += (s, e) =>
            {
                if (e.Prompt == aktifIstem)
                    KelimeOkunuyor?.Invoke(this, e);
            };

            sentezleyici.SpeakCompleted += (s, e) =>
            {
                if (e.Prompt == aktifIstem)
                {
                    aktifIstem = null;
                    DurumAyarla(OkumaDurumu.Hazir);
                }
            };
        }

        public int Hiz
        {
            get => sentezleyici.Rate;
            set => sentezleyici.Rate = value; // -10 ile 10 arası
        }

        public int SesDuzeyi
        {
            get => sentezleyici.Volume;
            set => sentezleyici.Volume = value; // 0 ile 100 arası
        }

        public string SeciliSes => sentezleyici.Voice.Name;

        public List<string> SesleriGetir()
        {
            var liste = new List<string>();
            foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
            {
                if (ses.Enabled)
                    liste.Add(ses.VoiceInfo.Name);
            }
            return liste;
        }

        public void SesSec(string sesAdi)
        {
            sentezleyici.SelectVoice(sesAdi);
        }

        public void Oku(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Okunacak metin boş olamaz.");

            Durdur();
            aktifIstem = sentezleyici.SpeakAsync(metin);
            DurumAyarla(OkumaDurumu.Okunuyor);
        }

        public void Duraklat()
        {
            if (Durum != OkumaDurumu.Okunuyor) return;
            sentezleyici.Pause();
            DurumAyarla(OkumaDurumu.Duraklatildi);
        }

        public void DevamEt()
        {
            if (Durum != OkumaDurumu.Duraklatildi) return;
            sentezleyici.Resume();
            DurumAyarla(OkumaDurumu.Okunuyor);
        }

        public void Durdur()
        {
            if (Durum == OkumaDurumu.Hazir) return;
            if (Durum == OkumaDurumu.Duraklatildi)
                sentezleyici.Resume(); // duraklatılmış okuma iptal edilmeden önce sürdürülmeli
            aktifIstem = null;
            sentezleyici.SpeakAsyncCancelAll();
            DurumAyarla(OkumaDurumu.Hazir);
        }

        private void DurumAyarla(OkumaDurumu yeniDurum)
        {
            Durum = yeniDurum;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose()
        {
            Durdur();
            sentezleyici.Dispose();
        }
    }
}
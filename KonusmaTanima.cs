using System.Globalization;
using System.Speech.Recognition;

namespace YMH219_SpeechApp
{
    // Speech-to-Text işlemlerini yöneten sınıf
    public class KonusmaTanima : IDisposable
    {
        private SpeechRecognitionEngine? motor;

        public bool Dinliyor { get; private set; }

        public event EventHandler<TanimaKaydi>? MetinTanindi;
        public event EventHandler<string>? TahminDegisti;
        public event EventHandler<int>? SesSeviyesiDegisti;
        public event EventHandler<string>? HataOlustu;
        public event EventHandler? DinlemeBitti;

        // Bilgisayarda yüklü konuşma tanıma dillerini döndürür
        public static List<CultureInfo> YukluDiller()
        {
            var liste = new List<CultureInfo>();
            try
            {
                foreach (RecognizerInfo bilgi in SpeechRecognitionEngine.InstalledRecognizers())
                    liste.Add(bilgi.Culture);
            }
            catch
            {
                // Tanıma altyapısı hiç yoksa boş liste döner
            }
            return liste;
        }

        public void Baslat(CultureInfo dil)
        {
            if (Dinliyor) return;
            MotoruKapat();

            try
            {
                motor = new SpeechRecognitionEngine(dil);
                motor.LoadGrammar(new DictationGrammar());
                motor.SetInputToDefaultAudioDevice(); // mikrofon yoksa hata verir

                motor.SpeechRecognized += Motor_SpeechRecognized;
                motor.SpeechHypothesized += (s, e) => TahminDegisti?.Invoke(this, e.Result.Text);
                motor.AudioLevelUpdated += (s, e) => SesSeviyesiDegisti?.Invoke(this, e.AudioLevel);
                motor.RecognizeCompleted += Motor_RecognizeCompleted;

                motor.RecognizeAsync(RecognizeMode.Multiple);
                Dinliyor = true;
            }
            catch
            {
                MotoruKapat();
                throw; // hata mesajını form gösterecek
            }
        }

        public void Durdur()
        {
            if (!Dinliyor || motor == null) return;
            Dinliyor = false;
            motor.RecognizeAsyncCancel();
        }

        private void Motor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(e.Result.Text)) return;
            MetinTanindi?.Invoke(this, new TanimaKaydi(e.Result.Text, e.Result.Confidence));
        }

        private void Motor_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            if (sender != motor) return; // eski motordan gelen olayı yok say
            if (e.Error != null)
                HataOlustu?.Invoke(this, e.Error.Message);
            Dinliyor = false;
            DinlemeBitti?.Invoke(this, EventArgs.Empty);
        }

        private void MotoruKapat()
        {
            if (motor == null) return;
            try
            {
                motor.RecognizeAsyncCancel();
                motor.Dispose();
            }
            catch
            {
                // kapatma sırasındaki hatalar önemsiz
            }
            motor = null;
            Dinliyor = false;
        }

        public void Dispose()
        {
            MotoruKapat();
        }
    }
}
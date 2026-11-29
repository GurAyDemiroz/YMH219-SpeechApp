using System.Speech.Recognition;

namespace YMH219_SpeechApp;

public class KonusmaTanima
{
    SpeechRecognitionEngine? motor;
    List<RecognizerInfo> taniyicilar;

    public bool Dinliyor { get; private set; }

    public event YaziOlayi? MetinTanindi;
    public event DurumOlayi? DinlemeBitti;

    public KonusmaTanima()
    {
        this.taniyicilar = new List<RecognizerInfo>();
        foreach (RecognizerInfo bilgi in SpeechRecognitionEngine.InstalledRecognizers())
        {
            this.taniyicilar.Add(bilgi);
        }
        this.Dinliyor = false;
    }

    public List<string> TaniyicilariGetir()
    {
        List<string> adlar = new List<string>();
        foreach (RecognizerInfo bilgi in taniyicilar)
        {
            adlar.Add(bilgi.Description + " (" + bilgi.Culture.Name + ")");
        }
        return adlar;
    }

    public void MikrofondanDinle(int taniyiciSirasi)
    {
        SpeechRecognitionEngine yeniMotor = MotorOlustur(taniyiciSirasi);
        yeniMotor.SetInputToDefaultAudioDevice();
        yeniMotor.RecognizeAsync(RecognizeMode.Multiple);
        motor = yeniMotor;
        Dinliyor = true;
    }

    public void Durdur()
    {
        if (motor != null && Dinliyor)
        {
            motor.RecognizeAsyncCancel();
        }
    }

    public void Kapat()
    {
        if (motor != null)
        {
            motor.Dispose();
            motor = null;
        }
        Dinliyor = false;
    }

    SpeechRecognitionEngine MotorOlustur(int taniyiciSirasi)
    {
        Kapat();
        SpeechRecognitionEngine yeniMotor = new SpeechRecognitionEngine(taniyicilar[taniyiciSirasi]);
        yeniMotor.LoadGrammar(new DictationGrammar());
        yeniMotor.SpeechRecognized += Motor_SpeechRecognized;
        yeniMotor.RecognizeCompleted += Motor_RecognizeCompleted;
        return yeniMotor;
    }

    void Motor_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
    {
        if (MetinTanindi != null)
        {
            MetinTanindi(e.Result.Text);
        }
    }

    void Motor_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        Dinliyor = false;
        if (DinlemeBitti != null)
        {
            DinlemeBitti();
        }
    }
}

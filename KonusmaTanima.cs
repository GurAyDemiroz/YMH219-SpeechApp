using System.Speech.Recognition;

namespace YMH219_SpeechApp;

public class KonusmaTanima
{
    SpeechRecognitionEngine? motor;
    List<RecognizerInfo> taniyicilar;

    public bool Dinliyor { get; private set; }

    public event YaziOlayi? MetinTanindi;
    public event DurumOlayi? DinlemeBitti;
    public event DurumOlayi? Anlasilamadi;
    public event YaziOlayi? HataOlustu;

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
        try
        {
            yeniMotor.SetInputToDefaultAudioDevice();
        }
        catch (Exception)
        {
            yeniMotor.Dispose();
            throw new KonusmaHatasi("Mikrofon bulunamadı ya da kullanılamıyor.\n\nBilgisayara bir mikrofon bağlı olduğundan ve Windows ayarlarında (Gizlilik ve güvenlik > Mikrofon) mikrofon erişiminin açık olduğundan emin olun.");
        }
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
        if (taniyicilar.Count == 0)
        {
            throw new KonusmaHatasi("Bu bilgisayarda yüklü bir konuşma tanıyıcı bulunamadı, konuşma tanıma servisine erişilemiyor.\n\nWindows'ta Ayarlar > Zaman ve dil > Konuşma bölümünden konuşma tanımayı destekleyen bir dil (ör. English - United States) yükleyip tekrar deneyin.");
        }
        if (taniyiciSirasi < 0 || taniyiciSirasi >= taniyicilar.Count)
        {
            throw new KonusmaHatasi("Listeden bir tanıyıcı seçin.");
        }

        Kapat();
        SpeechRecognitionEngine yeniMotor = new SpeechRecognitionEngine(taniyicilar[taniyiciSirasi]);
        try
        {
            yeniMotor.LoadGrammar(new DictationGrammar());
        }
        catch (Exception hata)
        {
            yeniMotor.Dispose();
            throw new KonusmaHatasi("Seçilen tanıyıcı serbest konuşmayı (dikte) desteklemiyor.\n\n" + hata.Message);
        }
        yeniMotor.SpeechRecognized += Motor_SpeechRecognized;
        yeniMotor.SpeechRecognitionRejected += Motor_SpeechRecognitionRejected;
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

    void Motor_SpeechRecognitionRejected(object? sender, SpeechRecognitionRejectedEventArgs e)
    {
        if (Anlasilamadi != null)
        {
            Anlasilamadi();
        }
    }

    void Motor_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
    {
        Dinliyor = false;
        if (e.Error != null && HataOlustu != null)
        {
            HataOlustu("Konuşma tanıma sırasında bir hata oluştu:\n" + e.Error.Message);
        }
        if (DinlemeBitti != null)
        {
            DinlemeBitti();
        }
    }
}

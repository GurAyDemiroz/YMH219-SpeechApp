using System.Speech.Recognition;

namespace YMH219_SpeechApp;

public class KonusmaTanima
{
    SpeechRecognitionEngine? motor;
    List<RecognizerInfo> taniyicilar;

    public bool Dinliyor { get; private set; }
    public bool DosyadanTaniyor { get; private set; }
    public List<TanimaSonucu> Sonuclar { get; private set; }

    public event SonucOlayi? MetinTanindi;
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
        this.DosyadanTaniyor = false;
        this.Sonuclar = new List<TanimaSonucu>();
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
        DosyadanTaniyor = false;
    }

    public void DosyadanTani(int taniyiciSirasi, string yol)
    {
        SpeechRecognitionEngine yeniMotor = MotorOlustur(taniyiciSirasi);
        try
        {
            yeniMotor.SetInputToWaveFile(yol);
        }
        catch (Exception hata)
        {
            yeniMotor.Dispose();
            throw new KonusmaHatasi("WAV dosyası açılamadı ya da biçimi desteklenmiyor.\n\n" + hata.Message);
        }
        yeniMotor.RecognizeAsync(RecognizeMode.Multiple);
        motor = yeniMotor;
        Dinliyor = true;
        DosyadanTaniyor = true;
    }

    public void Durdur()
    {
        if (motor != null && Dinliyor)
        {
            motor.RecognizeAsyncCancel();
        }
    }

    public void SonuclariTemizle()
    {
        Sonuclar.Clear();
    }

    public void TxtOlarakKaydet(string yol, string metin)
    {
        using (StreamWriter yazici = new StreamWriter(yol))
        {
            yazici.WriteLine("Speech App - Tanınan Metin");
            yazici.WriteLine("Kaydedilme zamanı: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            yazici.WriteLine();
            yazici.WriteLine(metin);
            yazici.WriteLine();
            yazici.WriteLine("Zaman damgalı sonuçlar (" + Sonuclar.Count + " adet):");
            foreach (TanimaSonucu sonuc in Sonuclar)
            {
                yazici.WriteLine(sonuc.ToString());
            }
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
        TanimaSonucu sonuc = new TanimaSonucu(e.Result.Text, (int)(e.Result.Confidence * 100));
        Sonuclar.Add(sonuc);
        if (MetinTanindi != null)
        {
            MetinTanindi(sonuc);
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
        if (e.Error != null)
        {
            if (HataOlustu != null)
            {
                HataOlustu("Konuşma tanıma sırasında bir hata oluştu:\n" + e.Error.Message);
            }
            return;
        }
        if (DinlemeBitti != null)
        {
            DinlemeBitti();
        }
    }
}

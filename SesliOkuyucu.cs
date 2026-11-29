using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

public class SesliOkuyucu
{
    SpeechSynthesizer sentezleyici;

    public bool Okuyor { get; private set; }
    public bool Duraklatildi { get; private set; }

    public int Hiz
    {
        get { return sentezleyici.Rate; }
        set { sentezleyici.Rate = value; }
    }

    public string SeciliSes
    {
        get
        {
            string? ad = sentezleyici.Voice.Name;
            if (ad == null)
            {
                return "";
            }
            return ad;
        }
    }

    public event DurumOlayi? OkumaBasladi;
    public event BitisOlayi? OkumaBitti;
    public event YaziOlayi? HataOlustu;

    public SesliOkuyucu()
    {
        this.sentezleyici = new SpeechSynthesizer();
        this.sentezleyici.SpeakStarted += Sentezleyici_SpeakStarted;
        this.sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
        this.Okuyor = false;
        this.Duraklatildi = false;
    }

    public List<string> SesleriGetir()
    {
        List<string> sesler = new List<string>();
        foreach (InstalledVoice ses in sentezleyici.GetInstalledVoices())
        {
            string? ad = ses.VoiceInfo.Name;
            if (ses.Enabled && ad != null)
            {
                sesler.Add(ad);
            }
        }
        return sesler;
    }

    public void SesSec(string sesAdi)
    {
        sentezleyici.SelectVoice(sesAdi);
    }

    public void Oku(string metin)
    {
        if (SesleriGetir().Count == 0)
        {
            throw new KonusmaHatasi("Bu bilgisayarda yüklü bir okuma sesi bulunamadı.\n\nWindows'ta Ayarlar > Zaman ve dil > Konuşma bölümünden bir ses yükleyin.");
        }

        Okuyor = true;
        try
        {
            sentezleyici.SpeakAsync(metin);
        }
        catch (Exception hata)
        {
            Okuyor = false;
            throw new KonusmaHatasi("Metin okunamadı, konuşma servisine erişilemiyor.\n\n" + hata.Message);
        }
    }

    public void WavOlarakKaydet(string metin, string yol)
    {
        sentezleyici.SetOutputToWaveFile(yol);
        try
        {
            sentezleyici.Speak(metin);
        }
        finally
        {
            sentezleyici.SetOutputToDefaultAudioDevice();
        }
    }

    public void Duraklat()
    {
        if (Okuyor && !Duraklatildi)
        {
            sentezleyici.Pause();
            Duraklatildi = true;
        }
    }

    public void DevamEt()
    {
        if (Duraklatildi)
        {
            sentezleyici.Resume();
            Duraklatildi = false;
        }
    }

    public void Durdur()
    {
        sentezleyici.SpeakAsyncCancelAll();
        DevamEt();
    }

    public void Kapat()
    {
        Durdur();
        sentezleyici.Dispose();
    }

    void Sentezleyici_SpeakStarted(object? sender, SpeakStartedEventArgs e)
    {
        if (OkumaBasladi != null)
        {
            OkumaBasladi();
        }
    }

    void Sentezleyici_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
    {
        Okuyor = false;
        Duraklatildi = false;
        if (e.Error != null)
        {
            if (HataOlustu != null)
            {
                HataOlustu("Metin okunamadı. Ses çıkışı (hoparlör ya da kulaklık) bulunamadı ya da kullanılamıyor.\n\n" + e.Error.Message);
            }
            return;
        }
        if (OkumaBitti != null)
        {
            OkumaBitti(e.Cancelled);
        }
    }
}

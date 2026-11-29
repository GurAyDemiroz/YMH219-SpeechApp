using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

public class SesliOkuyucu
{
    SpeechSynthesizer sentezleyici;

    public bool Okuyor { get; private set; }

    public event DurumOlayi? OkumaBasladi;
    public event DurumOlayi? OkumaBitti;

    public SesliOkuyucu()
    {
        this.sentezleyici = new SpeechSynthesizer();
        this.sentezleyici.SpeakStarted += Sentezleyici_SpeakStarted;
        this.sentezleyici.SpeakCompleted += Sentezleyici_SpeakCompleted;
        this.Okuyor = false;
    }

    public void Oku(string metin)
    {
        Okuyor = true;
        sentezleyici.SpeakAsync(metin);
    }

    public void Kapat()
    {
        sentezleyici.SpeakAsyncCancelAll();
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
        if (OkumaBitti != null)
        {
            OkumaBitti();
        }
    }
}

namespace YMH219_SpeechApp;

public class TanimaSonucu
{
    public DateTime Zaman { get; set; }
    public string Metin { get; set; }
    public int GuvenYuzdesi { get; set; }

    public TanimaSonucu(string metin, int guvenYuzdesi)
    {
        this.Zaman = DateTime.Now;
        this.Metin = metin;
        this.GuvenYuzdesi = guvenYuzdesi;
    }

    public override string ToString()
    {
        return Zaman.ToString("HH:mm:ss") + "   (%" + GuvenYuzdesi + ")   " + Metin;
    }
}

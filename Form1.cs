namespace YMH219_SpeechApp;

public partial class Form1 : Form
{
    SesliOkuyucu okuyucu;

    public Form1()
    {
        InitializeComponent();

        okuyucu = new SesliOkuyucu();
        okuyucu.OkumaBasladi += Okuyucu_OkumaBasladi;
        okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
    }

    private void btnOku_Click(object sender, EventArgs e)
    {
        if (rtbMetin.Text.Trim() == "")
        {
            MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            rtbMetin.Focus();
            return;
        }

        okuyucu.Oku(rtbMetin.Text);
        DurumSeridiniGuncelle();
        lblDurum.Text = "Metin okunuyor (" + rtbMetin.Text.Length + " karakter)";
    }

    void Okuyucu_OkumaBasladi()
    {
        DurumSeridiniGuncelle();
    }

    void Okuyucu_OkumaBitti()
    {
        DurumSeridiniGuncelle();
        lblDurum.Text = "Okuma bitti";
    }

    void DurumSeridiniGuncelle()
    {
        if (okuyucu.Okuyor)
        {
            pnlDurum.BackColor = Color.SeaGreen;
            lblIslem.Text = "OKUNUYOR...";
        }
        else
        {
            pnlDurum.BackColor = Color.Gray;
            lblIslem.Text = "HAZIR";
        }

        btnOku.Enabled = !okuyucu.Okuyor;
        rtbMetin.ReadOnly = okuyucu.Okuyor;
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        okuyucu.Kapat();
    }
}

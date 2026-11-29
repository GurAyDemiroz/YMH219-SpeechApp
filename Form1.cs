namespace YMH219_SpeechApp;

public partial class Form1 : Form
{
    SesliOkuyucu okuyucu;
    KonusmaTanima tanima;

    public Form1()
    {
        InitializeComponent();

        okuyucu = new SesliOkuyucu();
        okuyucu.OkumaBasladi += Okuyucu_OkumaBasladi;
        okuyucu.OkumaBitti += Okuyucu_OkumaBitti;
        okuyucu.HataOlustu += HataGoster;

        tanima = new KonusmaTanima();
        tanima.MetinTanindi += Tanima_MetinTanindi;
        tanima.DinlemeBitti += Tanima_DinlemeBitti;
        tanima.Anlasilamadi += Tanima_Anlasilamadi;
        tanima.HataOlustu += HataGoster;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        List<string> sesler = okuyucu.SesleriGetir();
        foreach (string ses in sesler)
        {
            cmbSes.Items.Add(ses);
        }
        if (sesler.Count > 0)
        {
            cmbSes.SelectedItem = okuyucu.SeciliSes;
        }

        List<string> taniyicilar = tanima.TaniyicilariGetir();
        foreach (string taniyici in taniyicilar)
        {
            cmbTaniyici.Items.Add(taniyici);
        }
        if (taniyicilar.Count == 0)
        {
            cmbTaniyici.Items.Add("(yüklü konuşma tanıyıcı yok)");
        }
        cmbTaniyici.SelectedIndex = 0;

        lblDurum.Text = "Hazır. Yüklü ses: " + sesler.Count + ", konuşma tanıyıcı: " + taniyicilar.Count;
    }

    private void cmbSes_SelectedIndexChanged(object sender, EventArgs e)
    {
        okuyucu.SesSec(cmbSes.Text);
        lblDurum.Text = "Seçilen ses: " + cmbSes.Text;
    }

    private void trkHiz_ValueChanged(object sender, EventArgs e)
    {
        okuyucu.Hiz = trkHiz.Value;
        lblHizDegeri.Text = trkHiz.Value.ToString();
    }

    private void btnOku_Click(object sender, EventArgs e)
    {
        if (rtbMetin.Text.Trim() == "")
        {
            MessageBox.Show("Okunacak bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            rtbMetin.Focus();
            return;
        }

        try
        {
            okuyucu.Oku(rtbMetin.Text);
        }
        catch (KonusmaHatasi hata)
        {
            MessageBox.Show(hata.Message, "Metin Okuma", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Metin okunamadı";
            return;
        }
        DurumSeridiniGuncelle();
        lblDurum.Text = "Metin okunuyor (" + rtbMetin.Text.Length + " karakter)";
    }

    private void btnWavKaydet_Click(object sender, EventArgs e)
    {
        if (rtbMetin.Text.Trim() == "")
        {
            MessageBox.Show("Kaydedilecek bir metin yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            rtbMetin.Focus();
            return;
        }

        saveFileDialog2.FileName = "okunan-metin-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".wav";
        if (saveFileDialog2.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            okuyucu.WavOlarakKaydet(rtbMetin.Text, saveFileDialog2.FileName);
            lblDurum.Text = "Ses dosyası kaydedildi: " + saveFileDialog2.FileName;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Ses dosyası kaydedilemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void Okuyucu_OkumaBasladi()
    {
        DurumSeridiniGuncelle();
    }

    void Okuyucu_OkumaBitti(bool iptalEdildi)
    {
        DurumSeridiniGuncelle();
        if (iptalEdildi)
        {
            lblDurum.Text = "Okuma durduruldu";
        }
        else
        {
            lblDurum.Text = "Okuma bitti";
        }
    }

    private void btnDuraklat_Click(object sender, EventArgs e)
    {
        if (okuyucu.Duraklatildi)
        {
            okuyucu.DevamEt();
            lblDurum.Text = "Okumaya devam ediliyor";
        }
        else
        {
            okuyucu.Duraklat();
            lblDurum.Text = "Okuma duraklatıldı";
        }
        DurumSeridiniGuncelle();
    }

    private void btnDurdur_Click(object sender, EventArgs e)
    {
        okuyucu.Durdur();
    }

    private void btnTemizle_Click(object sender, EventArgs e)
    {
        if (okuyucu.Okuyor)
        {
            okuyucu.Durdur();
        }
        rtbMetin.Clear();
        rtbMetin.Focus();
        lblDurum.Text = "Metin temizlendi";
    }

    private void btnDinle_Click(object sender, EventArgs e)
    {
        try
        {
            tanima.MikrofondanDinle(cmbTaniyici.SelectedIndex);
        }
        catch (KonusmaHatasi hata)
        {
            MessageBox.Show(hata.Message, "Konuşma Tanıma", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Dinleme başlatılamadı";
            return;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Dinleme başlatılamadı:\n" + hata.Message, "Konuşma Tanıma", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Dinleme başlatılamadı";
            return;
        }

        DurumSeridiniGuncelle();
        lblDurum.Text = "Dinleniyor, mikrofona konuşun";
    }

    private void btnDosyadanTani_Click(object sender, EventArgs e)
    {
        if (openFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            tanima.DosyadanTani(cmbTaniyici.SelectedIndex, openFileDialog1.FileName);
        }
        catch (KonusmaHatasi hata)
        {
            MessageBox.Show(hata.Message, "Konuşma Tanıma", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Dosyadan tanıma başlatılamadı";
            return;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Dosyadan tanıma başlatılamadı:\n" + hata.Message, "Konuşma Tanıma", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblDurum.Text = "Dosyadan tanıma başlatılamadı";
            return;
        }

        DurumSeridiniGuncelle();
        lblDurum.Text = "Dosya tanınıyor: " + openFileDialog1.FileName;
    }

    private void btnDinlemeyiDurdur_Click(object sender, EventArgs e)
    {
        tanima.Durdur();
    }

    void Tanima_MetinTanindi(TanimaSonucu sonuc)
    {
        if (txtTaninan.Text != "")
        {
            txtTaninan.AppendText(" ");
        }
        txtTaninan.AppendText(sonuc.Metin);

        lstSonuclar.Items.Add(sonuc);
        lstSonuclar.TopIndex = lstSonuclar.Items.Count - 1;
        lblDurum.Text = "Tanındı: " + sonuc.Metin;
    }

    private void btnTanimaTemizle_Click(object sender, EventArgs e)
    {
        tanima.SonuclariTemizle();
        txtTaninan.Clear();
        lstSonuclar.Items.Clear();
        lblDurum.Text = "Tanınan metin ve sonuç listesi temizlendi";
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (txtTaninan.Text.Trim() == "")
        {
            MessageBox.Show("Kaydedilecek bir metin yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        saveFileDialog1.FileName = "taninan-metin-" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".txt";
        if (saveFileDialog1.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            tanima.TxtOlarakKaydet(saveFileDialog1.FileName, txtTaninan.Text);
            lblDurum.Text = "Metin dosyaya kaydedildi: " + saveFileDialog1.FileName;
        }
        catch (Exception hata)
        {
            MessageBox.Show("Dosya yazılamadı:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnOkumayaAktar_Click(object sender, EventArgs e)
    {
        if (txtTaninan.Text.Trim() == "")
        {
            MessageBox.Show("Aktarılacak tanınmış bir metin yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (okuyucu.Okuyor)
        {
            okuyucu.Durdur();
        }
        rtbMetin.Text = txtTaninan.Text;
        lblDurum.Text = "Tanınan metin okuma alanına aktarıldı";
    }

    void Tanima_Anlasilamadi()
    {
        lblDurum.Text = "Söylenen anlaşılamadı, tekrar deneyin";
    }

    void HataGoster(string mesaj)
    {
        DurumSeridiniGuncelle();
        lblDurum.Text = "Hata oluştu";
        MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    void Tanima_DinlemeBitti()
    {
        DurumSeridiniGuncelle();
        if (tanima.DosyadanTaniyor)
        {
            lblDurum.Text = "Dosyadan tanıma bitti";
        }
        else
        {
            lblDurum.Text = "Dinleme durduruldu";
        }
    }

    void DurumSeridiniGuncelle()
    {
        if (tanima.Dinliyor && tanima.DosyadanTaniyor)
        {
            pnlDurum.BackColor = Color.Firebrick;
            lblIslem.Text = "● DOSYADAN TANINIYOR";
        }
        else if (tanima.Dinliyor)
        {
            pnlDurum.BackColor = Color.Firebrick;
            lblIslem.Text = "● DİNLENİYOR - mikrofona konuşun";
        }
        else if (okuyucu.Duraklatildi)
        {
            pnlDurum.BackColor = Color.DarkOrange;
            lblIslem.Text = "OKUMA DURAKLATILDI";
        }
        else if (okuyucu.Okuyor)
        {
            pnlDurum.BackColor = Color.SeaGreen;
            lblIslem.Text = "OKUNUYOR...";
        }
        else
        {
            pnlDurum.BackColor = Color.Gray;
            lblIslem.Text = "HAZIR";
        }

        btnOku.Enabled = !okuyucu.Okuyor && !tanima.Dinliyor;
        btnDuraklat.Enabled = okuyucu.Okuyor;
        btnDurdur.Enabled = okuyucu.Okuyor;
        if (okuyucu.Duraklatildi)
        {
            btnDuraklat.Text = "Devam Et";
        }
        else
        {
            btnDuraklat.Text = "Duraklat";
        }
        rtbMetin.ReadOnly = okuyucu.Okuyor;
        cmbSes.Enabled = !okuyucu.Okuyor;
        trkHiz.Enabled = !okuyucu.Okuyor;
        btnWavKaydet.Enabled = !okuyucu.Okuyor;

        btnDinle.Enabled = !tanima.Dinliyor && !okuyucu.Okuyor;
        btnDosyadanTani.Enabled = !tanima.Dinliyor && !okuyucu.Okuyor;
        btnDinlemeyiDurdur.Enabled = tanima.Dinliyor;
        cmbTaniyici.Enabled = !tanima.Dinliyor;
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        okuyucu.Kapat();
        tanima.Kapat();
    }
}

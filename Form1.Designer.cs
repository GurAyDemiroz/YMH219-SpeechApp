namespace YMH219_SpeechApp;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        pnlDurum = new Panel();
        lblIslem = new Label();
        grpOkuma = new GroupBox();
        lblMetin = new Label();
        rtbMetin = new RichTextBox();
        btnOku = new Button();
        btnDuraklat = new Button();
        btnDurdur = new Button();
        btnTemizle = new Button();
        lblSes = new Label();
        cmbSes = new ComboBox();
        lblHiz = new Label();
        trkHiz = new TrackBar();
        lblHizDegeri = new Label();
        btnWavKaydet = new Button();
        grpTanima = new GroupBox();
        lblTaniyici = new Label();
        cmbTaniyici = new ComboBox();
        btnDinle = new Button();
        btnDinlemeyiDurdur = new Button();
        btnDosyadanTani = new Button();
        lblTaninan = new Label();
        txtTaninan = new TextBox();
        lblSonuclar = new Label();
        lstSonuclar = new ListBox();
        btnKaydet = new Button();
        btnTanimaTemizle = new Button();
        btnOkumayaAktar = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        saveFileDialog1 = new SaveFileDialog();
        openFileDialog1 = new OpenFileDialog();
        saveFileDialog2 = new SaveFileDialog();
        pnlDurum.SuspendLayout();
        grpOkuma.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
        grpTanima.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // pnlDurum
        //
        pnlDurum.BackColor = Color.Gray;
        pnlDurum.Controls.Add(lblIslem);
        pnlDurum.Location = new Point(12, 12);
        pnlDurum.Name = "pnlDurum";
        pnlDurum.Size = new Size(876, 50);
        pnlDurum.TabIndex = 0;
        //
        // lblIslem
        //
        lblIslem.Dock = DockStyle.Fill;
        lblIslem.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblIslem.ForeColor = Color.White;
        lblIslem.Location = new Point(0, 0);
        lblIslem.Name = "lblIslem";
        lblIslem.Size = new Size(876, 50);
        lblIslem.TabIndex = 0;
        lblIslem.Text = "HAZIR";
        lblIslem.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grpOkuma
        //
        grpOkuma.Controls.Add(lblMetin);
        grpOkuma.Controls.Add(rtbMetin);
        grpOkuma.Controls.Add(btnOku);
        grpOkuma.Controls.Add(btnDuraklat);
        grpOkuma.Controls.Add(btnDurdur);
        grpOkuma.Controls.Add(btnTemizle);
        grpOkuma.Controls.Add(lblSes);
        grpOkuma.Controls.Add(cmbSes);
        grpOkuma.Controls.Add(lblHiz);
        grpOkuma.Controls.Add(trkHiz);
        grpOkuma.Controls.Add(lblHizDegeri);
        grpOkuma.Controls.Add(btnWavKaydet);
        grpOkuma.Location = new Point(12, 72);
        grpOkuma.Name = "grpOkuma";
        grpOkuma.Size = new Size(436, 500);
        grpOkuma.TabIndex = 1;
        grpOkuma.TabStop = false;
        grpOkuma.Text = "Metni Sesli Oku (Text-to-Speech)";
        //
        // lblMetin
        //
        lblMetin.AutoSize = true;
        lblMetin.Location = new Point(12, 24);
        lblMetin.Name = "lblMetin";
        lblMetin.Size = new Size(92, 15);
        lblMetin.TabIndex = 0;
        lblMetin.Text = "Okunacak metin:";
        //
        // rtbMetin
        //
        rtbMetin.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
        rtbMetin.Location = new Point(12, 44);
        rtbMetin.Name = "rtbMetin";
        rtbMetin.Size = new Size(412, 270);
        rtbMetin.TabIndex = 1;
        rtbMetin.Text = "Merhaba! Bu metin Windows'un konuşma motoru ile sesli okunuyor. Okuma sırasında duraklatıp devam ettirebilir ya da tamamen durdurabilirsiniz.";
        //
        // btnOku
        //
        btnOku.Location = new Point(12, 324);
        btnOku.Name = "btnOku";
        btnOku.Size = new Size(96, 34);
        btnOku.TabIndex = 2;
        btnOku.Text = "Oku";
        btnOku.UseVisualStyleBackColor = true;
        btnOku.Click += btnOku_Click;
        //
        // btnDuraklat
        //
        btnDuraklat.Enabled = false;
        btnDuraklat.Location = new Point(114, 324);
        btnDuraklat.Name = "btnDuraklat";
        btnDuraklat.Size = new Size(96, 34);
        btnDuraklat.TabIndex = 3;
        btnDuraklat.Text = "Duraklat";
        btnDuraklat.UseVisualStyleBackColor = true;
        btnDuraklat.Click += btnDuraklat_Click;
        //
        // btnDurdur
        //
        btnDurdur.Enabled = false;
        btnDurdur.Location = new Point(216, 324);
        btnDurdur.Name = "btnDurdur";
        btnDurdur.Size = new Size(96, 34);
        btnDurdur.TabIndex = 4;
        btnDurdur.Text = "Durdur";
        btnDurdur.UseVisualStyleBackColor = true;
        btnDurdur.Click += btnDurdur_Click;
        //
        // btnTemizle
        //
        btnTemizle.Location = new Point(318, 324);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(96, 34);
        btnTemizle.TabIndex = 5;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // lblSes
        //
        lblSes.AutoSize = true;
        lblSes.Location = new Point(12, 376);
        lblSes.Name = "lblSes";
        lblSes.Size = new Size(26, 15);
        lblSes.TabIndex = 6;
        lblSes.Text = "Ses:";
        //
        // cmbSes
        //
        cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSes.FormattingEnabled = true;
        cmbSes.Location = new Point(58, 372);
        cmbSes.Name = "cmbSes";
        cmbSes.Size = new Size(356, 23);
        cmbSes.TabIndex = 7;
        cmbSes.SelectedIndexChanged += cmbSes_SelectedIndexChanged;
        //
        // lblHiz
        //
        lblHiz.AutoSize = true;
        lblHiz.Location = new Point(12, 418);
        lblHiz.Name = "lblHiz";
        lblHiz.Size = new Size(27, 15);
        lblHiz.TabIndex = 8;
        lblHiz.Text = "Hız:";
        //
        // trkHiz
        //
        trkHiz.LargeChange = 2;
        trkHiz.Location = new Point(52, 410);
        trkHiz.Maximum = 10;
        trkHiz.Minimum = -10;
        trkHiz.Name = "trkHiz";
        trkHiz.Size = new Size(310, 45);
        trkHiz.TabIndex = 9;
        trkHiz.ValueChanged += trkHiz_ValueChanged;
        //
        // lblHizDegeri
        //
        lblHizDegeri.AutoSize = true;
        lblHizDegeri.Location = new Point(370, 418);
        lblHizDegeri.Name = "lblHizDegeri";
        lblHizDegeri.Size = new Size(13, 15);
        lblHizDegeri.TabIndex = 10;
        lblHizDegeri.Text = "0";
        //
        // btnWavKaydet
        //
        btnWavKaydet.Location = new Point(12, 456);
        btnWavKaydet.Name = "btnWavKaydet";
        btnWavKaydet.Size = new Size(150, 34);
        btnWavKaydet.TabIndex = 11;
        btnWavKaydet.Text = "WAV Olarak Kaydet";
        btnWavKaydet.UseVisualStyleBackColor = true;
        btnWavKaydet.Click += btnWavKaydet_Click;
        //
        // grpTanima
        //
        grpTanima.Controls.Add(lblTaniyici);
        grpTanima.Controls.Add(cmbTaniyici);
        grpTanima.Controls.Add(btnDinle);
        grpTanima.Controls.Add(btnDinlemeyiDurdur);
        grpTanima.Controls.Add(btnDosyadanTani);
        grpTanima.Controls.Add(lblTaninan);
        grpTanima.Controls.Add(txtTaninan);
        grpTanima.Controls.Add(lblSonuclar);
        grpTanima.Controls.Add(lstSonuclar);
        grpTanima.Controls.Add(btnKaydet);
        grpTanima.Controls.Add(btnTanimaTemizle);
        grpTanima.Controls.Add(btnOkumayaAktar);
        grpTanima.Location = new Point(460, 72);
        grpTanima.Name = "grpTanima";
        grpTanima.Size = new Size(428, 500);
        grpTanima.TabIndex = 2;
        grpTanima.TabStop = false;
        grpTanima.Text = "Konuşmayı Metne Çevir (Speech-to-Text)";
        //
        // lblTaniyici
        //
        lblTaniyici.AutoSize = true;
        lblTaniyici.Location = new Point(12, 28);
        lblTaniyici.Name = "lblTaniyici";
        lblTaniyici.Size = new Size(54, 15);
        lblTaniyici.TabIndex = 0;
        lblTaniyici.Text = "Tanıyıcı:";
        //
        // cmbTaniyici
        //
        cmbTaniyici.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTaniyici.FormattingEnabled = true;
        cmbTaniyici.Location = new Point(76, 24);
        cmbTaniyici.Name = "cmbTaniyici";
        cmbTaniyici.Size = new Size(340, 23);
        cmbTaniyici.TabIndex = 1;
        //
        // btnDinle
        //
        btnDinle.Location = new Point(12, 58);
        btnDinle.Name = "btnDinle";
        btnDinle.Size = new Size(132, 34);
        btnDinle.TabIndex = 2;
        btnDinle.Text = "Dinlemeyi Başlat";
        btnDinle.UseVisualStyleBackColor = true;
        btnDinle.Click += btnDinle_Click;
        //
        // btnDinlemeyiDurdur
        //
        btnDinlemeyiDurdur.Enabled = false;
        btnDinlemeyiDurdur.Location = new Point(150, 58);
        btnDinlemeyiDurdur.Name = "btnDinlemeyiDurdur";
        btnDinlemeyiDurdur.Size = new Size(110, 34);
        btnDinlemeyiDurdur.TabIndex = 3;
        btnDinlemeyiDurdur.Text = "Durdur";
        btnDinlemeyiDurdur.UseVisualStyleBackColor = true;
        btnDinlemeyiDurdur.Click += btnDinlemeyiDurdur_Click;
        //
        // btnDosyadanTani
        //
        btnDosyadanTani.Location = new Point(266, 58);
        btnDosyadanTani.Name = "btnDosyadanTani";
        btnDosyadanTani.Size = new Size(150, 34);
        btnDosyadanTani.TabIndex = 4;
        btnDosyadanTani.Text = "WAV Dosyasından Tanı";
        btnDosyadanTani.UseVisualStyleBackColor = true;
        btnDosyadanTani.Click += btnDosyadanTani_Click;
        //
        // lblTaninan
        //
        lblTaninan.AutoSize = true;
        lblTaninan.Location = new Point(12, 102);
        lblTaninan.Name = "lblTaninan";
        lblTaninan.Size = new Size(84, 15);
        lblTaninan.TabIndex = 5;
        lblTaninan.Text = "Tanınan metin:";
        //
        // txtTaninan
        //
        txtTaninan.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
        txtTaninan.Location = new Point(12, 122);
        txtTaninan.Multiline = true;
        txtTaninan.Name = "txtTaninan";
        txtTaninan.ScrollBars = ScrollBars.Vertical;
        txtTaninan.Size = new Size(404, 150);
        txtTaninan.TabIndex = 6;
        //
        // lblSonuclar
        //
        lblSonuclar.AutoSize = true;
        lblSonuclar.Location = new Point(12, 282);
        lblSonuclar.Name = "lblSonuclar";
        lblSonuclar.Size = new Size(101, 15);
        lblSonuclar.TabIndex = 7;
        lblSonuclar.Text = "Tanıma sonuçları:";
        //
        // lstSonuclar
        //
        lstSonuclar.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
        lstSonuclar.FormattingEnabled = true;
        lstSonuclar.HorizontalScrollbar = true;
        lstSonuclar.IntegralHeight = false;
        lstSonuclar.Location = new Point(12, 302);
        lstSonuclar.Name = "lstSonuclar";
        lstSonuclar.Size = new Size(404, 140);
        lstSonuclar.TabIndex = 8;
        //
        // btnKaydet
        //
        btnKaydet.Location = new Point(12, 452);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(150, 34);
        btnKaydet.TabIndex = 9;
        btnKaydet.Text = "TXT Olarak Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // btnTanimaTemizle
        //
        btnTanimaTemizle.Location = new Point(168, 452);
        btnTanimaTemizle.Name = "btnTanimaTemizle";
        btnTanimaTemizle.Size = new Size(96, 34);
        btnTanimaTemizle.TabIndex = 10;
        btnTanimaTemizle.Text = "Temizle";
        btnTanimaTemizle.UseVisualStyleBackColor = true;
        btnTanimaTemizle.Click += btnTanimaTemizle_Click;
        //
        // btnOkumayaAktar
        //
        btnOkumayaAktar.Location = new Point(270, 452);
        btnOkumayaAktar.Name = "btnOkumayaAktar";
        btnOkumayaAktar.Size = new Size(146, 34);
        btnOkumayaAktar.TabIndex = 11;
        btnOkumayaAktar.Text = "Okuma Alanına Aktar";
        btnOkumayaAktar.UseVisualStyleBackColor = true;
        btnOkumayaAktar.Click += btnOkumayaAktar_Click;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Location = new Point(0, 588);
        statusStrip1.Name = "statusStrip1";
        statusStrip1.Size = new Size(900, 22);
        statusStrip1.TabIndex = 3;
        statusStrip1.Text = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Size = new Size(36, 17);
        lblDurum.Text = "Hazır";
        //
        // saveFileDialog1
        //
        saveFileDialog1.DefaultExt = "txt";
        saveFileDialog1.Filter = "Metin dosyası (*.txt)|*.txt";
        saveFileDialog1.Title = "Tanınan Metni TXT Olarak Kaydet";
        //
        // openFileDialog1
        //
        openFileDialog1.Filter = "WAV ses dosyası (*.wav)|*.wav";
        openFileDialog1.Title = "Tanınacak WAV Dosyasını Seç";
        //
        // saveFileDialog2
        //
        saveFileDialog2.DefaultExt = "wav";
        saveFileDialog2.Filter = "WAV ses dosyası (*.wav)|*.wav";
        saveFileDialog2.Title = "Okunan Metni WAV Olarak Kaydet";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 610);
        Controls.Add(statusStrip1);
        Controls.Add(grpTanima);
        Controls.Add(grpOkuma);
        Controls.Add(pnlDurum);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Speech App - Metin Okuma ve Konuşma Tanıma";
        FormClosing += Form1_FormClosing;
        Load += Form1_Load;
        pnlDurum.ResumeLayout(false);
        grpOkuma.ResumeLayout(false);
        grpOkuma.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
        grpTanima.ResumeLayout(false);
        grpTanima.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlDurum;
    private Label lblIslem;
    private GroupBox grpOkuma;
    private Label lblMetin;
    private RichTextBox rtbMetin;
    private Button btnOku;
    private Button btnDuraklat;
    private Button btnDurdur;
    private Button btnTemizle;
    private Label lblSes;
    private ComboBox cmbSes;
    private Label lblHiz;
    private TrackBar trkHiz;
    private Label lblHizDegeri;
    private Button btnWavKaydet;
    private GroupBox grpTanima;
    private Label lblTaniyici;
    private ComboBox cmbTaniyici;
    private Button btnDinle;
    private Button btnDinlemeyiDurdur;
    private Button btnDosyadanTani;
    private Label lblTaninan;
    private TextBox txtTaninan;
    private Label lblSonuclar;
    private ListBox lstSonuclar;
    private Button btnKaydet;
    private Button btnTanimaTemizle;
    private Button btnOkumayaAktar;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private SaveFileDialog saveFileDialog1;
    private OpenFileDialog openFileDialog1;
    private SaveFileDialog saveFileDialog2;
}

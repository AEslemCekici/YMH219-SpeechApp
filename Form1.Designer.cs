namespace YMH219_SpeechApp
{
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
            grpTts = new GroupBox();
            grpStt = new GroupBox();
            lblTtsDurum = new Label();
            lblSttDurum = new Label();
            lblKarakter = new Label();
            lblSes = new Label();
            lblHiz = new Label();
            lblHizDeger = new Label();
            rtbMetin = new RichTextBox();
            cmbSes = new ComboBox();
            trkHiz = new TrackBar();
            lblSesDuzeyi = new Label();
            trkSesDuzeyi = new TrackBar();
            lblSesDuzeyiDeger = new Label();
            lblDil = new Label();
            lblMikrofon = new Label();
            lblTahmin = new Label();
            cmbDil = new ComboBox();
            prgMikrofon = new ProgressBar();
            rtbTaninan = new RichTextBox();
            lvGecmis = new ListView();
            btnDinle = new Button();
            btnDinlemeDurdur = new Button();
            btnSttTemizle = new Button();
            btnKayitlariKaydet = new Button();
            btnMetniKaydet = new Button();
            btnDosyaAc = new Button();
            btnTemizle = new Button();
            btnDurdur = new Button();
            btnDuraklat = new Button();
            btnOku = new Button();
            grpTts.SuspendLayout();
            grpStt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkSesDuzeyi).BeginInit();
            SuspendLayout();
            // 
            // grpTts
            // 
            grpTts.Controls.Add(btnMetniKaydet);
            grpTts.Controls.Add(btnDosyaAc);
            grpTts.Controls.Add(btnTemizle);
            grpTts.Controls.Add(btnDurdur);
            grpTts.Controls.Add(btnDuraklat);
            grpTts.Controls.Add(btnOku);
            grpTts.Controls.Add(lblSesDuzeyiDeger);
            grpTts.Controls.Add(trkSesDuzeyi);
            grpTts.Controls.Add(lblSesDuzeyi);
            grpTts.Controls.Add(trkHiz);
            grpTts.Controls.Add(cmbSes);
            grpTts.Controls.Add(rtbMetin);
            grpTts.Controls.Add(lblHizDeger);
            grpTts.Controls.Add(lblHiz);
            grpTts.Controls.Add(lblSes);
            grpTts.Controls.Add(lblKarakter);
            grpTts.Location = new Point(15, 55);
            grpTts.Name = "grpTts";
            grpTts.Size = new Size(520, 600);
            grpTts.TabIndex = 0;
            grpTts.TabStop = false;
            grpTts.Text = "Metni Sese Dönüştür (Text-to-Speech)";
            // 
            // grpStt
            // 
            grpStt.Controls.Add(btnKayitlariKaydet);
            grpStt.Controls.Add(btnSttTemizle);
            grpStt.Controls.Add(btnDinlemeDurdur);
            grpStt.Controls.Add(btnDinle);
            grpStt.Controls.Add(lvGecmis);
            grpStt.Controls.Add(rtbTaninan);
            grpStt.Controls.Add(prgMikrofon);
            grpStt.Controls.Add(cmbDil);
            grpStt.Controls.Add(lblTahmin);
            grpStt.Controls.Add(lblMikrofon);
            grpStt.Controls.Add(lblDil);
            grpStt.Location = new Point(560, 55);
            grpStt.Name = "grpStt";
            grpStt.Size = new Size(520, 600);
            grpStt.TabIndex = 1;
            grpStt.TabStop = false;
            grpStt.Text = "Sesi Metne Dönüştür (Speech-to-Text)";
            // 
            // lblTtsDurum
            // 
            lblTtsDurum.Location = new Point(15, 12);
            lblTtsDurum.Name = "lblTtsDurum";
            lblTtsDurum.Size = new Size(520, 34);
            lblTtsDurum.TabIndex = 2;
            lblTtsDurum.Text = "OKUMA: HAZIR";
            lblTtsDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSttDurum
            // 
            lblSttDurum.Location = new Point(560, 12);
            lblSttDurum.Name = "lblSttDurum";
            lblSttDurum.Size = new Size(520, 34);
            lblSttDurum.TabIndex = 3;
            lblSttDurum.Text = "DİNLEME: KAPALI";
            lblSttDurum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKarakter
            // 
            lblKarakter.AutoSize = true;
            lblKarakter.Location = new Point(15, 298);
            lblKarakter.Name = "lblKarakter";
            lblKarakter.Size = new Size(150, 20);
            lblKarakter.TabIndex = 0;
            lblKarakter.Text = "0 karakter  |  0 kelime";
            // 
            // lblSes
            // 
            lblSes.AutoSize = true;
            lblSes.Location = new Point(15, 333);
            lblSes.Name = "lblSes";
            lblSes.Size = new Size(34, 20);
            lblSes.TabIndex = 1;
            lblSes.Text = "Ses:";
            // 
            // lblHiz
            // 
            lblHiz.AutoSize = true;
            lblHiz.Location = new Point(15, 375);
            lblHiz.Name = "lblHiz";
            lblHiz.Size = new Size(86, 20);
            lblHiz.TabIndex = 2;
            lblHiz.Text = "Okuma hızı:";
            // 
            // lblHizDeger
            // 
            lblHizDeger.AutoSize = true;
            lblHizDeger.Location = new Point(455, 375);
            lblHizDeger.Name = "lblHizDeger";
            lblHizDeger.Size = new Size(17, 20);
            lblHizDeger.TabIndex = 3;
            lblHizDeger.Text = "0";
            // 
            // rtbMetin
            // 
            rtbMetin.Location = new Point(15, 30);
            rtbMetin.Name = "rtbMetin";
            rtbMetin.Size = new Size(490, 260);
            rtbMetin.TabIndex = 4;
            rtbMetin.Text = "";
            // 
            // cmbSes
            // 
            cmbSes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSes.FormattingEnabled = true;
            cmbSes.Location = new Point(120, 330);
            cmbSes.Name = "cmbSes";
            cmbSes.Size = new Size(385, 28);
            cmbSes.TabIndex = 5;
            // 
            // trkHiz
            // 
            trkHiz.Location = new Point(115, 370);
            trkHiz.Minimum = -10;
            trkHiz.Name = "trkHiz";
            trkHiz.Size = new Size(330, 56);
            trkHiz.TabIndex = 6;
            trkHiz.TickFrequency = 2;
            // 
            // lblSesDuzeyi
            // 
            lblSesDuzeyi.AutoSize = true;
            lblSesDuzeyi.Location = new Point(15, 425);
            lblSesDuzeyi.Name = "lblSesDuzeyi";
            lblSesDuzeyi.Size = new Size(81, 20);
            lblSesDuzeyi.TabIndex = 7;
            lblSesDuzeyi.Text = "Ses düzeyi:";
            // 
            // trkSesDuzeyi
            // 
            trkSesDuzeyi.Location = new Point(115, 420);
            trkSesDuzeyi.Maximum = 100;
            trkSesDuzeyi.Name = "trkSesDuzeyi";
            trkSesDuzeyi.Size = new Size(330, 56);
            trkSesDuzeyi.TabIndex = 8;
            trkSesDuzeyi.TickFrequency = 10;
            trkSesDuzeyi.Value = 100;
            // 
            // lblSesDuzeyiDeger
            // 
            lblSesDuzeyiDeger.AutoSize = true;
            lblSesDuzeyiDeger.Location = new Point(455, 425);
            lblSesDuzeyiDeger.Name = "lblSesDuzeyiDeger";
            lblSesDuzeyiDeger.Size = new Size(45, 20);
            lblSesDuzeyiDeger.TabIndex = 9;
            lblSesDuzeyiDeger.Text = "%100";
            // 
            // lblDil
            // 
            lblDil.AutoSize = true;
            lblDil.Location = new Point(15, 33);
            lblDil.Name = "lblDil";
            lblDil.Size = new Size(84, 20);
            lblDil.TabIndex = 6;
            lblDil.Text = "Tanıma dili:";
            // 
            // lblMikrofon
            // 
            lblMikrofon.AutoSize = true;
            lblMikrofon.Location = new Point(15, 70);
            lblMikrofon.Name = "lblMikrofon";
            lblMikrofon.Size = new Size(72, 20);
            lblMikrofon.TabIndex = 7;
            lblMikrofon.Text = "Mikrofon:";
            // 
            // lblTahmin
            // 
            lblTahmin.Location = new Point(15, 100);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(490, 22);
            lblTahmin.TabIndex = 8;
            lblTahmin.Text = "Anlık: -";
            // 
            // cmbDil
            // 
            cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDil.FormattingEnabled = true;
            cmbDil.Location = new Point(120, 30);
            cmbDil.Name = "cmbDil";
            cmbDil.Size = new Size(385, 28);
            cmbDil.TabIndex = 9;
            // 
            // prgMikrofon
            // 
            prgMikrofon.Location = new Point(120, 70);
            prgMikrofon.Name = "prgMikrofon";
            prgMikrofon.Size = new Size(385, 18);
            prgMikrofon.TabIndex = 10;
            // 
            // rtbTaninan
            // 
            rtbTaninan.Location = new Point(15, 125);
            rtbTaninan.Name = "rtbTaninan";
            rtbTaninan.Size = new Size(490, 165);
            rtbTaninan.TabIndex = 11;
            rtbTaninan.Text = "";
            // 
            // lvGecmis
            // 
            lvGecmis.FullRowSelect = true;
            lvGecmis.GridLines = true;
            lvGecmis.Location = new Point(15, 300);
            lvGecmis.Name = "lvGecmis";
            lvGecmis.Size = new Size(490, 165);
            lvGecmis.TabIndex = 12;
            lvGecmis.UseCompatibleStateImageBehavior = false;
            lvGecmis.View = View.Details;
            // 
            // btnDinle
            // 
            btnDinle.Location = new Point(15, 480);
            btnDinle.Name = "btnDinle";
            btnDinle.Size = new Size(160, 38);
            btnDinle.TabIndex = 13;
            btnDinle.Text = "● Dinlemeyi Başlat";
            btnDinle.UseVisualStyleBackColor = true;
            // 
            // btnDinlemeDurdur
            // 
            btnDinlemeDurdur.Location = new Point(180, 480);
            btnDinlemeDurdur.Name = "btnDinlemeDurdur";
            btnDinlemeDurdur.Size = new Size(160, 38);
            btnDinlemeDurdur.TabIndex = 14;
            btnDinlemeDurdur.Text = "■ Durdur";
            btnDinlemeDurdur.UseVisualStyleBackColor = true;
            // 
            // btnSttTemizle
            // 
            btnSttTemizle.Location = new Point(345, 480);
            btnSttTemizle.Name = "btnSttTemizle";
            btnSttTemizle.Size = new Size(160, 38);
            btnSttTemizle.TabIndex = 15;
            btnSttTemizle.Text = "Temizle";
            btnSttTemizle.UseVisualStyleBackColor = true;
            // 
            // btnKayitlariKaydet
            // 
            btnKayitlariKaydet.Location = new Point(15, 530);
            btnKayitlariKaydet.Name = "btnKayitlariKaydet";
            btnKayitlariKaydet.Size = new Size(490, 38);
            btnKayitlariKaydet.TabIndex = 16;
            btnKayitlariKaydet.Text = "Kayıtları .txt Olarak Kaydet";
            btnKayitlariKaydet.UseVisualStyleBackColor = true;
            // 
            // btnMetniKaydet
            // 
            btnMetniKaydet.Location = new Point(265, 530);
            btnMetniKaydet.Name = "btnMetniKaydet";
            btnMetniKaydet.Size = new Size(240, 38);
            btnMetniKaydet.TabIndex = 15;
            btnMetniKaydet.Text = "Metni .txt Olarak Kaydet";
            btnMetniKaydet.UseVisualStyleBackColor = true;
            // 
            // btnDosyaAc
            // 
            btnDosyaAc.Location = new Point(15, 530);
            btnDosyaAc.Name = "btnDosyaAc";
            btnDosyaAc.Size = new Size(240, 38);
            btnDosyaAc.TabIndex = 14;
            btnDosyaAc.Text = "Dosyadan Metin Aç";
            btnDosyaAc.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(390, 480);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(115, 38);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnDurdur
            // 
            btnDurdur.Location = new Point(265, 480);
            btnDurdur.Name = "btnDurdur";
            btnDurdur.Size = new Size(115, 38);
            btnDurdur.TabIndex = 12;
            btnDurdur.Text = "■ Durdur";
            btnDurdur.UseVisualStyleBackColor = true;
            // 
            // btnDuraklat
            // 
            btnDuraklat.Location = new Point(140, 480);
            btnDuraklat.Name = "btnDuraklat";
            btnDuraklat.Size = new Size(115, 38);
            btnDuraklat.TabIndex = 11;
            btnDuraklat.Text = "|| Duraklat";
            btnDuraklat.UseVisualStyleBackColor = true;
            // 
            // btnOku
            // 
            btnOku.Location = new Point(15, 480);
            btnOku.Name = "btnOku";
            btnOku.Size = new Size(115, 38);
            btnOku.TabIndex = 10;
            btnOku.Text = "▶ Oku";
            btnOku.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1092, 673);
            Controls.Add(lblSttDurum);
            Controls.Add(lblTtsDurum);
            Controls.Add(grpStt);
            Controls.Add(grpTts);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1Speech App - Metin ve Ses Dönüştürücü";
            grpTts.ResumeLayout(false);
            grpTts.PerformLayout();
            grpStt.ResumeLayout(false);
            grpStt.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkHiz).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkSesDuzeyi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTts;
        private GroupBox grpStt;
        private Label lblTtsDurum;
        private Label lblSttDurum;
        private Label lblSesDuzeyiDeger;
        private TrackBar trkSesDuzeyi;
        private Label lblSesDuzeyi;
        private TrackBar trkHiz;
        private ComboBox cmbSes;
        private RichTextBox rtbMetin;
        private Label lblHizDeger;
        private Label lblHiz;
        private Label lblSes;
        private Label lblKarakter;
        private ListView lvGecmis;
        private RichTextBox rtbTaninan;
        private ProgressBar prgMikrofon;
        private ComboBox cmbDil;
        private Label lblTahmin;
        private Label lblMikrofon;
        private Label lblDil;
        private Button btnKayitlariKaydet;
        private Button btnSttTemizle;
        private Button btnDinlemeDurdur;
        private Button btnDinle;
        private Button btnMetniKaydet;
        private Button btnDosyaAc;
        private Button btnTemizle;
        private Button btnDurdur;
        private Button btnDuraklat;
        private Button btnOku;
    }
}

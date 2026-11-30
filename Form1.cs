using System.Globalization;

namespace YMH219_SpeechApp
{
    public partial class Form1 : Form
    {
        // ---------- Renkler ----------
        private static readonly Color RenkKoyu = Color.FromArgb(33, 47, 79);
        private static readonly Color RenkMavi = Color.FromArgb(0, 120, 215);
        private static readonly Color RenkYesil = Color.FromArgb(39, 174, 96);
        private static readonly Color RenkTuruncu = Color.FromArgb(230, 126, 34);
        private static readonly Color RenkKirmizi = Color.FromArgb(192, 57, 43);
        private static readonly Color RenkGri = Color.FromArgb(127, 140, 141);
        private static readonly Color RenkPasif = Color.FromArgb(200, 205, 210);
        private static readonly Color RenkVurgu = Color.FromArgb(255, 235, 59);
        private static readonly Color RenkArkaPlan = Color.FromArgb(236, 240, 245);

        private const string TtsBaslik = "Metni Sese Dönüştür (Text-to-Speech)";
        private const string SttBaslik = "Sesi Metne Dönüştür (Speech-to-Text)";

        // ---------- Nesneler ----------
        private readonly MetinOkuyucu okuyucu = new MetinOkuyucu();
        private readonly KonusmaTanima tanima = new KonusmaTanima();
        private readonly List<TanimaKaydi> kayitlar = new List<TanimaKaydi>();
        private List<CultureInfo> diller = new List<CultureInfo>();
        private bool sesVar;
        private int vurguBaslangic = -1;
        private int vurguUzunluk;

        public Form1()
        {
            InitializeComponent();
            GorunumuAyarla();
            OlaylariBagla();
            SesleriYukle();
            DilleriYukle();
            KarakterSayisiniGuncelle();
            TtsDurumunuGoster();
            SttDurumunuGoster();
        }

        // ================= GÖRÜNÜM =================
        private void GorunumuAyarla()
        {
            BackColor = RenkArkaPlan;
            grpTts.BackColor = Color.White;
            grpStt.BackColor = Color.White;
            grpTts.ForeColor = RenkKoyu;
            grpStt.ForeColor = RenkKoyu;
            trkHiz.BackColor = Color.White;
            trkSesDuzeyi.BackColor = Color.White;

            foreach (Label lbl in new[] { lblTtsDurum, lblSttDurum })
            {
                lblTtsDurum.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                lbl.ForeColor = Color.White;
                lbl.BackColor = RenkGri;
            }

            rtbMetin.Font = new Font("Segoe UI", 11F);
            rtbMetin.BackColor = Color.White;
            rtbTaninan.Font = new Font("Segoe UI", 11F);
            rtbTaninan.BackColor = Color.White;
            rtbMetin.Text = "Merhaba! Bu uygulama yazdığınız metni sesli okuyabilir ve mikrofondan söylediklerinizi metne dönüştürebilir.";

            lblKarakter.ForeColor = RenkGri;
            lblTahmin.ForeColor = RenkGri;
            lblTahmin.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblTahmin.AutoEllipsis = true;

            lvGecmis.Columns.Clear();
            lvGecmis.Columns.Add("Saat", 75);
            lvGecmis.Columns.Add("Tanınan Metin", 330);
            lvGecmis.Columns.Add("Güven", 60);
            lvGecmis.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            prgMikrofon.Maximum = 100;

            ButonStili(btnOku, RenkYesil);
            ButonStili(btnDuraklat, RenkTuruncu);
            ButonStili(btnDurdur, RenkKirmizi);
            ButonStili(btnTemizle, RenkGri);
            ButonStili(btnDosyaAc, RenkMavi);
            ButonStili(btnMetniKaydet, RenkMavi);
            ButonStili(btnDinle, RenkKirmizi);
            ButonStili(btnDinlemeDurdur, RenkKoyu);
            ButonStili(btnSttTemizle, RenkGri);
            ButonStili(btnKayitlariKaydet, RenkMavi);
        }

        private static void ButonStili(Button btn, Color renk)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.BackColor = renk;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            // Pasif buton gri görünsün
            btn.EnabledChanged += (s, e) => btn.BackColor = btn.Enabled ? renk : RenkPasif;
        }

        // ================= OLAYLAR =================
        private void OlaylariBagla()
        {
            // Text-to-Speech
            btnOku.Click += BtnOku_Click;
            btnDuraklat.Click += BtnDuraklat_Click;
            btnDurdur.Click += (s, e) => okuyucu.Durdur();
            btnTemizle.Click += (s, e) => { rtbMetin.Clear(); rtbMetin.Focus(); };
            btnDosyaAc.Click += BtnDosyaAc_Click;
            btnMetniKaydet.Click += BtnMetniKaydet_Click;
            cmbSes.SelectedIndexChanged += CmbSes_SelectedIndexChanged;
            trkHiz.ValueChanged += (s, e) =>
            {
                lblHizDeger.Text = trkHiz.Value.ToString();
                okuyucu.Hiz = trkHiz.Value;
            };
            trkSesDuzeyi.ValueChanged += (s, e) =>
            {
                lblSesDuzeyiDeger.Text = "%" + trkSesDuzeyi.Value;
                okuyucu.SesDuzeyi = trkSesDuzeyi.Value;
            };
            rtbMetin.TextChanged += (s, e) => KarakterSayisiniGuncelle();

            okuyucu.DurumDegisti += (s, e) => ArayuzdeCalistir(TtsDurumunuGoster);
            okuyucu.KelimeOkunuyor += (s, e) =>
                ArayuzdeCalistir(() => KelimeyiVurgula(e.CharacterPosition, e.CharacterCount));

            // Speech-to-Text
            btnDinle.Click += BtnDinle_Click;
            btnDinlemeDurdur.Click += (s, e) => { tanima.Durdur(); SttDurumunuGoster(); };
            btnSttTemizle.Click += (s, e) =>
            {
                rtbTaninan.Clear();
                lvGecmis.Items.Clear();
                kayitlar.Clear();
            };
            btnKayitlariKaydet.Click += BtnKayitlariKaydet_Click;

            tanima.MetinTanindi += (s, kayit) => ArayuzdeCalistir(() => KaydiEkle(kayit));
            tanima.TahminDegisti += (s, metin) => ArayuzdeCalistir(() => lblTahmin.Text = "Anlık: " + metin);
            tanima.SesSeviyesiDegisti += (s, seviye) =>
                ArayuzdeCalistir(() => prgMikrofon.Value = Math.Clamp(seviye, 0, 100));
            tanima.HataOlustu += (s, mesaj) => ArayuzdeCalistir(() =>
                MessageBox.Show("Konuşma tanıma sırasında hata oluştu:\n" + mesaj,
                    "Konuşma Servisi Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error));
            tanima.DinlemeBitti += (s, e) => ArayuzdeCalistir(SttDurumunuGoster);

            // Kaynakları serbest bırak
            FormClosing += (s, e) =>
            {
                tanima.Dispose();
                okuyucu.Dispose();
            };
        }

        // Konuşma olayları farklı iş parçacığından gelebilir; arayüz güvenli güncellenir
        private void ArayuzdeCalistir(Action islem)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
                BeginInvoke(islem);
            else
                islem();
        }

        // ================= TEXT-TO-SPEECH =================
        private void SesleriYukle()
        {
            cmbSes.Items.Clear();
            try
            {
                foreach (string ses in okuyucu.SesleriGetir())
                    cmbSes.Items.Add(ses);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses listesi alınamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            sesVar = cmbSes.Items.Count > 0;
            if (!sesVar)
            {
                cmbSes.Items.Add("Yüklü ses bulunamadı");
                cmbSes.SelectedIndex = 0;
                return;
            }

            // Türkçe ses varsa onu seç, yoksa varsayılan sesi seç
            int index = -1;
            for (int i = 0; i < cmbSes.Items.Count; i++)
            {
                string ad = cmbSes.Items[i]!.ToString()!;
                if (ad.Contains("Turkish") || ad.Contains("Tolga"))
                {
                    index = i;
                    break;
                }
            }
            if (index < 0) index = cmbSes.Items.IndexOf(okuyucu.SeciliSes);
            cmbSes.SelectedIndex = index >= 0 ? index : 0;
        }

        private void CmbSes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!sesVar || cmbSes.SelectedItem == null) return;
            try
            {
                okuyucu.SesSec(cmbSes.SelectedItem.ToString()!);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ses seçilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOku_Click(object? sender, EventArgs e)
        {
            try
            {
                VurguyuTemizle();
                okuyucu.Hiz = trkHiz.Value;
                okuyucu.SesDuzeyi = trkSesDuzeyi.Value;
                okuyucu.Oku(rtbMetin.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Metin okunamadı. Ses çıkış cihazını kontrol edin.\n\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDuraklat_Click(object? sender, EventArgs e)
        {
            if (okuyucu.Durum == OkumaDurumu.Okunuyor)
                okuyucu.Duraklat();
            else if (okuyucu.Durum == OkumaDurumu.Duraklatildi)
                okuyucu.DevamEt();
        }

        private void TtsDurumunuGoster()
        {
            switch (okuyucu.Durum)
            {
                case OkumaDurumu.Okunuyor:
                    lblTtsDurum.Text = "OKUMA: OKUNUYOR...";
                    lblTtsDurum.BackColor = RenkYesil;
                    btnDuraklat.Text = "|| Duraklat";
                    break;
                case OkumaDurumu.Duraklatildi:
                    lblTtsDurum.Text = "OKUMA: DURAKLATILDI";
                    lblTtsDurum.BackColor = RenkTuruncu;
                    btnDuraklat.Text = "▶ Devam Et";
                    break;
                default:
                    lblTtsDurum.Text = "OKUMA: HAZIR";
                    lblTtsDurum.BackColor = RenkGri;
                    btnDuraklat.Text = "|| Duraklat";
                    VurguyuTemizle();
                    break;
            }

            bool hazir = okuyucu.Durum == OkumaDurumu.Hazir;
            grpTts.Text = hazir ? TtsBaslik : "► AKTİF: " + TtsBaslik;
            btnOku.Enabled = hazir && sesVar;
            btnDuraklat.Enabled = !hazir;
            btnDurdur.Enabled = !hazir;
            btnTemizle.Enabled = hazir;
            btnDosyaAc.Enabled = hazir;
            cmbSes.Enabled = hazir && sesVar;
            rtbMetin.ReadOnly = !hazir;
        }

        // Okunan kelimeyi sarı renkle işaretler
        private void KelimeyiVurgula(int baslangic, int uzunluk)
        {
            if (okuyucu.Durum == OkumaDurumu.Hazir) return;
            VurguyuTemizle();
            if (baslangic < 0 || baslangic + uzunluk > rtbMetin.TextLength) return;

            rtbMetin.Select(baslangic, uzunluk);
            rtbMetin.SelectionBackColor = RenkVurgu;
            rtbMetin.Select(baslangic, 0);
            vurguBaslangic = baslangic;
            vurguUzunluk = uzunluk;
        }

        private void VurguyuTemizle()
        {
            if (vurguBaslangic < 0) return;
            if (vurguBaslangic + vurguUzunluk <= rtbMetin.TextLength)
            {
                rtbMetin.Select(vurguBaslangic, vurguUzunluk);
                rtbMetin.SelectionBackColor = rtbMetin.BackColor;
                rtbMetin.Select(0, 0);
            }
            vurguBaslangic = -1;
        }

        private void KarakterSayisiniGuncelle()
        {
            int kelime = rtbMetin.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
            lblKarakter.Text = $"{rtbMetin.TextLength} karakter  |  {kelime} kelime";
        }

        private void BtnDosyaAc_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Metin dosyaları (*.txt)|*.txt",
                Title = "Okunacak metin dosyasını seçin"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                rtbMetin.Text = File.ReadAllText(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya okunamadı: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnMetniKaydet_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbMetin.Text))
            {
                MessageBox.Show("Kaydedilecek metin yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyaları (*.txt)|*.txt",
                FileName = "metin.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                File.WriteAllText(dialog.FileName, rtbMetin.Text);
                MessageBox.Show("Metin kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= SPEECH-TO-TEXT =================
        private void DilleriYukle()
        {
            diller = KonusmaTanima.YukluDiller();
            cmbDil.Items.Clear();

            if (diller.Count == 0)
            {
                cmbDil.Items.Add("Yüklü konuşma tanıma dili bulunamadı");
                cmbDil.SelectedIndex = 0;
                return;
            }

            foreach (CultureInfo dil in diller)
                cmbDil.Items.Add($"{dil.DisplayName} ({dil.Name})");

            int tr = diller.FindIndex(d => d.Name == "tr-TR");
            cmbDil.SelectedIndex = tr >= 0 ? tr : 0;
        }

        private void BtnDinle_Click(object? sender, EventArgs e)
        {
            if (diller.Count == 0)
            {
                MessageBox.Show(
                    "Bu bilgisayarda yüklü bir konuşma tanıma motoru bulunamadı.\n\n" +
                    "Çözüm: Windows Ayarlar > Saat ve dil > Dil ve bölge bölümünden " +
                    "İngilizce (ABD) dil paketini 'Konuşma tanıma' seçeneğiyle yükleyin.",
                    "Konuşma Servisi Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                tanima.Baslat(diller[cmbDil.SelectedIndex]);
                lblTahmin.Text = "Anlık: (dinleniyor, konuşabilirsiniz...)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Mikrofona veya konuşma servisine erişilemedi.\n\n" +
                    "• Mikrofonun takılı ve varsayılan kayıt cihazı olduğundan emin olun.\n" +
                    "• Ayarlar > Gizlilik ve güvenlik > Mikrofon izinlerini kontrol edin.\n\n" +
                    "Ayrıntı: " + ex.Message,
                    "Mikrofon Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            SttDurumunuGoster();
        }

        private void SttDurumunuGoster()
        {
            bool dinliyor = tanima.Dinliyor;
            lblSttDurum.Text = dinliyor ? "DİNLEME: AKTİF (konuşabilirsiniz)" : "DİNLEME: KAPALI";
            lblSttDurum.BackColor = dinliyor ? RenkKirmizi : RenkGri;
            grpStt.Text = dinliyor ? "► AKTİF: " + SttBaslik : SttBaslik;
            btnDinle.Enabled = !dinliyor;
            btnDinlemeDurdur.Enabled = dinliyor;
            cmbDil.Enabled = !dinliyor && diller.Count > 0;

            if (!dinliyor)
            {
                prgMikrofon.Value = 0;
                lblTahmin.Text = "Anlık: -";
            }
        }

        private void KaydiEkle(TanimaKaydi kayit)
        {
            kayitlar.Add(kayit);

            if (rtbTaninan.TextLength > 0) rtbTaninan.AppendText(" ");
            rtbTaninan.AppendText(kayit.Metin);
            rtbTaninan.ScrollToCaret();

            var satir = new ListViewItem(kayit.Zaman.ToString("HH:mm:ss"));
            satir.SubItems.Add(kayit.Metin);
            satir.SubItems.Add(kayit.GuvenYuzde);
            lvGecmis.Items.Add(satir);
            satir.EnsureVisible();

            lblTahmin.Text = "Anlık: -";
        }

        private void BtnKayitlariKaydet_Click(object? sender, EventArgs e)
        {
            if (kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek konuşma kaydı yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Metin dosyaları (*.txt)|*.txt",
                FileName = "konusma-kayitlari.txt"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                var satirlar = new List<string>
                {
                    "Speech App - Konuşma Tanıma Kayıtları",
                    "Oluşturulma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
                    ""
                };
                foreach (TanimaKaydi kayit in kayitlar)
                    satirlar.Add(kayit.ToString());
                satirlar.Add("");
                satirlar.Add("Tam metin:");
                satirlar.Add(rtbTaninan.Text);

                File.WriteAllLines(dialog.FileName, satirlar);
                MessageBox.Show("Kayıtlar kaydedildi:\n" + dialog.FileName, "Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
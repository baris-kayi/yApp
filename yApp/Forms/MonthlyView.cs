using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    public partial class MonthlyView : Form
    {
        private Color clrBackground = Color.White;
        private Color clrAccent = Color.FromArgb(99, 102, 241);
        private Color clrText = Color.FromArgb(20, 20, 30);
        private Color clrSubText = Color.FromArgb(100, 100, 120);
        private Color clrCard = Color.FromArgb(245, 245, 250);
        private Color clrBorder = Color.FromArgb(220, 220, 235);

        private Panel leftPanel;
        private Panel rightPanel;

        public MonthlyView()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "yApp — Aylık Görünüm";
            this.Size = new Size(1100, 720);
            this.MinimumSize = new Size(1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── SOL PANEL ────────────────────────────
            leftPanel = new Panel();
            leftPanel.Location = new Point(0, 0);
            leftPanel.Size = new Size(520, this.ClientSize.Height);
            leftPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            this.Controls.Add(leftPanel);

            // ── SAĞ PANEL ────────────────────────────
            rightPanel = new Panel();
            rightPanel.Location = new Point(520, 0);
            rightPanel.Size = new Size(this.ClientSize.Width - 520, this.ClientSize.Height);
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            this.Controls.Add(rightPanel);

            // Ayırıcı çizgi
            Panel ayirici = new Panel();
            ayirici.Location = new Point(519, 0);
            ayirici.Size = new Size(1, this.ClientSize.Height);
            ayirici.BackColor = clrBorder;
            this.Controls.Add(ayirici);

            this.ResumeLayout();

            BuildLeftPanel();
            BuildRightPanel();
        }

        //private void BuildLeftPanel()
        //{
        //    DateTime bugun = DateTime.Today;
        //    CultureInfo trCulture = new CultureInfo("tr-TR");
        //    string yearMonth = bugun.ToString("yyyy-MM");

        //    // Ay başlığı
        //    Label lblAy = new Label();
        //    lblAy.Text = bugun.ToString("MMMM yyyy", trCulture).ToUpper();
        //    lblAy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
        //    lblAy.ForeColor = clrAccent;
        //    lblAy.Location = new Point(20, 20);
        //    lblAy.AutoSize = true;
        //    leftPanel.Controls.Add(lblAy);

        //    // Haftanın günleri başlıkları
        //    string[] gunBasliklari = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
        //    int kareBoyutu = 62;
        //    int baslangicX = 15;
        //    int baslangicY = 60;

        //    for (int i = 0; i < 7; i++)
        //    {
        //        Label lblGun = new Label();
        //        lblGun.Text = gunBasliklari[i];
        //        lblGun.Font = new Font("Segoe UI", 8, FontStyle.Bold);
        //        lblGun.ForeColor = clrSubText;
        //        lblGun.Size = new Size(kareBoyutu, 20);
        //        lblGun.Location = new Point(baslangicX + i * kareBoyutu, baslangicY);
        //        lblGun.TextAlign = ContentAlignment.MiddleCenter;
        //        leftPanel.Controls.Add(lblGun);
        //    }

        //    // Ayın ilk günü hangi gün?
        //    DateTime ayinIlkGunu = new DateTime(bugun.Year, bugun.Month, 1);
        //    int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
        //    // Pazartesi = 0 olacak şekilde düzelt
        //    ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

        //    // Ayın kaç günü var?
        //    int ayinGunSayisi = DateTime.DaysInMonth(bugun.Year, bugun.Month);
        //    int gunY = baslangicY + 28;

        //    var gorevler = MonthlyTaskService.GetMonthlyTasks(yearMonth);

        //    for (int gun = 1; gun <= ayinGunSayisi; gun++)
        //    {
        //        int toplamIndex = ilkGunIndex + gun - 1;
        //        int satir = toplamIndex / 7;
        //        int sutun = toplamIndex % 7;
        //        bool bugunMu = gun == bugun.Day;

        //        // Gün karesi
        //        Panel gunKare = new Panel();
        //        gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
        //        gunKare.Location = new Point(
        //            baslangicX + sutun * kareBoyutu + 2,
        //            gunY + satir * kareBoyutu + 2);
        //        gunKare.BackColor = bugunMu ? clrAccent : Color.White;
        //        gunKare.Cursor = Cursors.Hand;

        //        // Gün numarası
        //        Label lblGunNo = new Label();
        //        lblGunNo.Text = gun.ToString();
        //        lblGunNo.Font = new Font("Segoe UI", 10,
        //            bugunMu ? FontStyle.Bold : FontStyle.Regular);
        //        lblGunNo.ForeColor = bugunMu ? Color.White : clrText;
        //        lblGunNo.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
        //        lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
        //        gunKare.Controls.Add(lblGunNo);




        //        leftPanel.Controls.Add(gunKare);
        //    }
        //}


        private void BuildLeftPanel()
        {
            DateTime bugun = DateTime.Today;
            CultureInfo trCulture = new CultureInfo("tr-TR");
            string yearMonth = bugun.ToString("yyyy-MM");

            // Ay başlığı
            Label lblAy = new Label();
            lblAy.Text = bugun.ToString("MMMM yyyy", trCulture).ToUpper();
            lblAy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblAy.ForeColor = clrAccent;
            lblAy.Location = new Point(20, 20);
            lblAy.AutoSize = true;
            leftPanel.Controls.Add(lblAy);

            // Haftanın günleri başlıkları
            string[] gunBasliklari = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
            int kareBoyutu = 62;
            int baslangicX = 15;
            int baslangicY = 60;

            for (int i = 0; i < 7; i++)
            {
                Label lblGun = new Label();
                lblGun.Text = gunBasliklari[i];
                lblGun.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblGun.ForeColor = clrSubText;
                lblGun.Size = new Size(kareBoyutu, 20);
                lblGun.Location = new Point(baslangicX + i * kareBoyutu, baslangicY);
                lblGun.TextAlign = ContentAlignment.MiddleCenter;
                leftPanel.Controls.Add(lblGun);
            }

            // Ayın ilk günü hangi gün?
            DateTime ayinIlkGunu = new DateTime(bugun.Year, bugun.Month, 1);
            int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
            ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

            // Ayın kaç günü var?
            int ayinGunSayisi = DateTime.DaysInMonth(bugun.Year, bugun.Month);
            int gunY = baslangicY + 28;

            // Kayıtlı görevleri getir
            var gorevler = MonthlyTaskService.GetMonthlyTasks(yearMonth);

            for (int gun = 1; gun <= ayinGunSayisi; gun++)
            {
                int toplamIndex = ilkGunIndex + gun - 1;
                int satir = toplamIndex / 7;
                int sutun = toplamIndex % 7;
                bool bugunMu = gun == bugun.Day;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                gunKare.Location = new Point(
                    baslangicX + sutun * kareBoyutu + 2,
                    gunY + satir * kareBoyutu + 2);
                gunKare.BackColor = bugunMu ? clrAccent : Color.White;
                gunKare.Cursor = Cursors.Hand;

                // Gün numarası
                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 10,
                    bugunMu ? FontStyle.Bold : FontStyle.Regular);
                lblGunNo.ForeColor = bugunMu ? Color.White : clrText;
                lblGunNo.Size = new Size(kareBoyutu - 4, 24);
                lblGunNo.Location = new Point(0, 2);
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                gunKare.Controls.Add(lblGunNo);

                // O güne ait renkli noktalar
                int noktaX = 4;
                int noktaY = gunKare.Height - 12;
                foreach (var gorev in gorevler)
                {
                    if (gorev.Days.Contains(gun))
                    {
                        Panel nokta = new Panel();
                        nokta.Size = new Size(8, 8);
                        nokta.Location = new Point(noktaX, noktaY);
                        nokta.BackColor = ColorTranslator.FromHtml(gorev.Color);
                        // Yuvarlak nokta için
                        nokta.Region = new Region(new System.Drawing.Drawing2D.GraphicsPath());
                        System.Drawing.Drawing2D.GraphicsPath path =
                            new System.Drawing.Drawing2D.GraphicsPath();
                        path.AddEllipse(0, 0, 8, 8);
                        nokta.Region = new Region(path);
                        gunKare.Controls.Add(nokta);
                        noktaX += 11;
                    }
                }

                leftPanel.Controls.Add(gunKare);
            }

            // Takvimin altı — kaç satır var hesapla
            int toplamSatir = ((ilkGunIndex + ayinGunSayisi - 1) / 7) + 1;
            int takvimAlti = gunY + toplamSatir * kareBoyutu + 15;

            // Ayırıcı çizgi
            Panel cizgi = new Panel();
            cizgi.Location = new Point(15, takvimAlti);
            cizgi.Size = new Size(leftPanel.Width - 30, 1);
            cizgi.BackColor = clrBorder;
            leftPanel.Controls.Add(cizgi);

            // Görev Ekle butonu
            Button btnGorevEkle = new Button();
            btnGorevEkle.Text = "+ Görev Ekle";
            btnGorevEkle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnGorevEkle.Size = new Size(130, 34);
            btnGorevEkle.Location = new Point(15, takvimAlti + 10);
            btnGorevEkle.FlatStyle = FlatStyle.Flat;
            btnGorevEkle.FlatAppearance.BorderSize = 0;
            btnGorevEkle.BackColor = clrAccent;
            btnGorevEkle.ForeColor = Color.White;
            btnGorevEkle.Cursor = Cursors.Hand;
            btnGorevEkle.Click += (s, e) =>
            {
                using (MonthlyTaskForm form = new MonthlyTaskForm(yearMonth))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        // Takvimi yenile
                        leftPanel.Controls.Clear();
                        BuildLeftPanel();
                    }
                }
            };
            leftPanel.Controls.Add(btnGorevEkle);

            // Görev açıklamaları
            int aciklamaY = takvimAlti + 55;


            

            foreach (var gorev in gorevler)
            {
                var gorevKopyasi = gorev;

                // Renkli nokta
                Panel noktaAciklama = new Panel();
                noktaAciklama.Size = new Size(12, 12);
                noktaAciklama.Location = new Point(15, aciklamaY + 4);
                noktaAciklama.BackColor = ColorTranslator.FromHtml(gorev.Color);
                System.Drawing.Drawing2D.GraphicsPath path2 =
                    new System.Drawing.Drawing2D.GraphicsPath();
                path2.AddEllipse(0, 0, 12, 12);
                noktaAciklama.Region = new Region(path2);
                leftPanel.Controls.Add(noktaAciklama);

                // Görev tanımı — tıklanabilir
                Label lblGorevAdi = new Label();
                lblGorevAdi.Text = gorev.Title;
                lblGorevAdi.Font = new Font("Segoe UI", 9);
                lblGorevAdi.ForeColor = clrText;
                lblGorevAdi.Location = new Point(33, aciklamaY);
                lblGorevAdi.AutoSize = true;
                lblGorevAdi.Cursor = Cursors.Hand;

                // Context menu oluştur
                ContextMenuStrip menu = new ContextMenuStrip();

                ToolStripMenuItem btnSil = new ToolStripMenuItem();
                btnSil.Text = "🗑 Sil";
                btnSil.ForeColor = Color.FromArgb(239, 68, 68);
                btnSil.Click += (s, e) =>
                {
                    DialogResult sonuc = MessageBox.Show(
                        "\"" + gorevKopyasi.Title + "\" görevini silmek istiyor musun?",
                        "Görevi Sil",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (sonuc == DialogResult.Yes)
                    {
                        MonthlyTaskService.DeleteMonthlyTask(gorevKopyasi.Id);
                        leftPanel.Controls.Clear();
                        BuildLeftPanel();
                    }
                };

                ToolStripMenuItem btnDuzenle = new ToolStripMenuItem();
                btnDuzenle.Text = "✏ Düzenle";
                btnDuzenle.ForeColor = clrText;
                btnDuzenle.Click += (s, e) =>
                {
                    using (MonthlyTaskForm form = new MonthlyTaskForm(
                        yearMonth, gorevKopyasi))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            leftPanel.Controls.Clear();
                            BuildLeftPanel();
                        }
                    }
                };

                menu.Items.Add(btnDuzenle);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(btnSil);

                lblGorevAdi.Click += (s, e) =>
                {
                    menu.Show(lblGorevAdi, new Point(0, lblGorevAdi.Height));
                };

                leftPanel.Controls.Add(lblGorevAdi);
                aciklamaY += 25;
            }


        }







        private void BuildRightPanel()
        {
            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "Aylık Hedefler / Planlar";
            //lblBaslik.Font = new Font("Papyrus", 14, FontStyle.Bold);
            //lblBaslik.Font = new Font("Ink Free", 18, FontStyle.Bold);
            lblBaslik.Font = new Font("Segoe Script", 16, FontStyle.Bold);
            lblBaslik.ForeColor = clrAccent;
            lblBaslik.Location = new Point(150, 15);
            lblBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblBaslik);

            // Alt başlık
            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = DateTime.Now.ToString("MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR")).ToUpper();
            lblAltBaslik.Font = new Font("Palatino Linotype", 10, FontStyle.Bold | FontStyle.Italic);
            lblAltBaslik.ForeColor = Color.FromArgb(45, 52, 54); // Mürekkep rengi tonu
            lblAltBaslik.Location = new Point(260, 48);
            lblAltBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblAltBaslik);

            // Üst ayırıcı çizgi
            Panel ustCizgi = new Panel();
            ustCizgi.Location = new Point(15, 72);
            ustCizgi.Size = new Size(rightPanel.Width - 30, 1);
            ustCizgi.BackColor = clrBorder;
            rightPanel.Controls.Add(ustCizgi);

            // ── KAYDIRILAN ALAN ──────────────────────
            Panel scrollPanel = new Panel();
            //this.ActiveControl = null;
            scrollPanel.Location = new Point(10, 82);
            scrollPanel.Size = new Size(rightPanel.Width - 20, rightPanel.Height - 92);
            scrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scrollPanel.BackColor = Color.FromArgb(255, 252, 240);
            scrollPanel.AutoScroll = true;
            rightPanel.Controls.Add(scrollPanel);

            // ── İÇ PANEL (satırlar buraya eklenecek) ──
            Panel icPanel = new Panel();
            icPanel.Location = new Point(0, 0);
            icPanel.Width = scrollPanel.Width - 20;
            icPanel.BackColor = Color.FromArgb(255, 252, 240);
            icPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            scrollPanel.Controls.Add(icPanel);

            // Kaydedilmiş hedefleri yükle
            string kayitDosyasi = System.IO.Path.Combine(
                Application.StartupPath,
                "hedefler_" + DateTime.Now.ToString("yyyy_MM") + ".json");

            List<string[]> kayitliHedefler = new List<string[]>();
            if (System.IO.File.Exists(kayitDosyasi))
            {
                string[] satirlar = System.IO.File.ReadAllLines(kayitDosyasi);
                foreach (string satir in satirlar)
                {
                    string[] parca = satir.Split('|');
                    if (parca.Length == 2)
                        kayitliHedefler.Add(parca);
                }
            }

            // 15 satır başlangıç
            int satirSayisi = Math.Max(15, kayitliHedefler.Count + 1);
            int satirYuksekligi = 38;

            for (int i = 0; i < satirSayisi; i++)
            {
                string metin = i < kayitliHedefler.Count ? kayitliHedefler[i][0] : "";
                bool tamamlandi = i < kayitliHedefler.Count && kayitliHedefler[i][1] == "1";
                SatirEkle(icPanel, i, metin, tamamlandi, satirYuksekligi, kayitDosyasi);
            }

            // İç panel yüksekliğini ayarla
            icPanel.Height = satirSayisi * satirYuksekligi + 10;
        }

        private void SatirEkle(Panel icPanel, int index, string metin, bool tamamlandi, int satirYuksekligi, string kayitDosyasi)
        {
            int satirY = index * satirYuksekligi;

            // Alt çizgi
            Panel altCizgi = new Panel();
            altCizgi.Location = new Point(0, satirY + satirYuksekligi - 1);
            altCizgi.Size = new Size(icPanel.Width, 1);
            altCizgi.BackColor = Color.FromArgb(180, 170, 140);
            altCizgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(altCizgi);

            // Satır numarası
            Label lblNo = new Label();
            lblNo.Text = (index + 1).ToString();
            lblNo.Font = new Font("Segoe UI", 8);
            lblNo.ForeColor = Color.FromArgb(180, 170, 140);
            lblNo.Size = new Size(25, satirYuksekligi - 2);
            lblNo.Location = new Point(5, satirY + 2);
            lblNo.TextAlign = ContentAlignment.MiddleCenter;
            icPanel.Controls.Add(lblNo);

            // Hedef yazı kutusu
            TextBox txtHedef = new TextBox();
            txtHedef.Font = new Font("Segoe UI", 10);
            txtHedef.Location = new Point(35, satirY + 6);
            txtHedef.Size = new Size(icPanel.Width - 75, 24);
            txtHedef.BorderStyle = BorderStyle.None;
            txtHedef.BackColor = Color.FromArgb(255, 252, 240);
            txtHedef.ForeColor = tamamlandi
                ? Color.FromArgb(150, 150, 150)
                : Color.FromArgb(20, 20, 30);
            txtHedef.Text = metin;
            txtHedef.ReadOnly = tamamlandi;
            txtHedef.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(txtHedef);

            // Uygulama açılışında üstü çizili efekti uygula
            if (tamamlandi)
            {
                txtHedef.Font = new Font("Segoe UI", 10, FontStyle.Strikeout);
                txtHedef.ForeColor = Color.FromArgb(150, 150, 150);
            }
            else
            {
                txtHedef.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                txtHedef.ForeColor = Color.FromArgb(20, 20, 30);
            }

            // Tik kutucuğu
            CheckBox chkTamamla = new CheckBox();
            chkTamamla.Size = new Size(20, 20);
            chkTamamla.Location = new Point(icPanel.Width - 30, satirY + 9);
            chkTamamla.Checked = tamamlandi;
            chkTamamla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icPanel.Controls.Add(chkTamamla);

            // Tik işaretlenince
            chkTamamla.CheckedChanged += (s, e) =>
            {
                bool isChecked = chkTamamla.Checked;
                txtHedef.ForeColor = isChecked
                    ? Color.FromArgb(150, 150, 150)
                    : Color.FromArgb(20, 20, 30);
                txtHedef.ReadOnly = isChecked;

                if (isChecked)
                {
                    // Üstü çizili efekt için font güncelle
                    txtHedef.Font = new Font("Segoe UI", 10, FontStyle.Strikeout);
                }
                else
                {
                    txtHedef.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }

                KaydetHedefler(icPanel, kayitDosyasi, satirYuksekligi);
            };

            // Son satıra yazılınca yeni satır ekle
            txtHedef.TextChanged += (s, e) =>
            {
                // Bu son satır mı?
                int mevcutSatir = icPanel.Height / satirYuksekligi;
                if (index == mevcutSatir - 1 && !string.IsNullOrEmpty(txtHedef.Text))
                {
                    // Yeni satır ekle
                    int yeniIndex = mevcutSatir;
                    SatirEkle(icPanel, yeniIndex, "", false, satirYuksekligi, kayitDosyasi);
                    icPanel.Height += satirYuksekligi;

                    // ScrollPanel'i yeni yüksekliği tanıması için yenile
                    Panel scrollPanel = icPanel.Parent as Panel;
                    if (scrollPanel != null)
                    {
                        scrollPanel.AutoScrollMinSize = new Size(0, icPanel.Height);
                        scrollPanel.Invalidate();
                    }

                    
                }

                KaydetHedefler(icPanel, kayitDosyasi, satirYuksekligi);
            };
        }

        private void KaydetHedefler(Panel icPanel, string kayitDosyasi, int satirYuksekligi)
        {
            List<string> satirlar = new List<string>();

            int satirSayisi = icPanel.Height / satirYuksekligi;
            for (int i = 0; i < satirSayisi; i++)
            {
                TextBox txt = null;
                CheckBox chk = null;

                foreach (Control ctrl in icPanel.Controls)
                {
                    if (ctrl is TextBox t && ctrl.Location.Y >= i * satirYuksekligi
                        && ctrl.Location.Y < (i + 1) * satirYuksekligi)
                        txt = t;

                    if (ctrl is CheckBox c && ctrl.Location.Y >= i * satirYuksekligi
                        && ctrl.Location.Y < (i + 1) * satirYuksekligi)
                        chk = c;
                }

                if (txt != null && chk != null)
                    satirlar.Add(txt.Text + "|" + (chk.Checked ? "1" : "0"));
            }

            // Sadece 15'in üzerindeki BOŞ satırları kayıt listesinden çıkar
            while (satirlar.Count > 15)
            {
                string sonSatir = satirlar[satirlar.Count - 1];
                string sonMetin = sonSatir.Split('|')[0];

                if (string.IsNullOrWhiteSpace(sonMetin))
                    satirlar.RemoveAt(satirlar.Count - 1);
                else
                    break;
            }

            System.IO.File.WriteAllLines(kayitDosyasi, satirlar);
        }





        private void ApplyTheme()
        {
            this.BackColor = clrBackground;
            leftPanel.BackColor = clrBackground;
            rightPanel.BackColor = Color.FromArgb(255, 252, 240);
        }
    }

}

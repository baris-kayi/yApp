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
using yApp.Helpers;
using yApp.Database;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    public partial class MonthlyView : Form
    {

        private Panel leftPanel;
        private Panel rightPanel;

        private DateTime gosterilenAy = DateTime.Today;

        // Sağ paneldeki hedef satırları. Kaydederken kontrolleri koordinata
        // göre aramak yerine doğrudan bu listeden okunur.
        private class HedefSatiri
        {
            public TextBox Metin;
            public CheckBox Tamamlandi;
        }

        private List<HedefSatiri> hedefSatirlari = new List<HedefSatiri>();
        private string aktifYearMonth;

        // Ayın verisi panelleri kurmadan önce tek blokta okunur: iki ayrı
        // hata penceresi çıkmaz ve hedefler okunamadıysa satırlar hiç
        // kurulmaz — böylece boş satırlar kayıtlı hedeflerin üzerine yazmaz.
        private List<MonthlyTaskItem> aylikGorevler = new List<MonthlyTaskItem>();
        private List<GoalService.GoalItem> aylikHedefler;   // null: okunamadı

        public MonthlyView()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();

            // Form kapanırken son düzenlemeler kaybolmasın. Kaydedilemezse
            // kullanıcıyı formda kilitlemeden kararı ona bırakıyoruz.
            this.FormClosing += (s, e) =>
            {
                if (HedefleriKaydet(sessiz: true)) return;

                DialogResult cevap = MessageBox.Show(this,
                    "Your monthly goals could not be saved.\n\n"
                    + "Close anyway? Unsaved changes will be lost.",
                    "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap == DialogResult.No) e.Cancel = true;
            };
        }

        // Gösterilen ayın görevlerini ve hedeflerini okur. Paneller çizilmeden
        // önce çağrılır; okuma başarısızsa hata bir kez gösterilir.
        private void VeriYukle()
        {
            string yearMonth = gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            List<MonthlyTaskItem> gorevler = null;
            List<GoalService.GoalItem> hedefler = null;

            bool okundu = DatabaseUi.Try(this, "This month could not be loaded.",
                () =>
                {
                    gorevler = MonthlyTaskService.GetMonthlyTasks(yearMonth);
                    hedefler = GoalService.GetGoals(yearMonth);
                });

            aylikGorevler = gorevler ?? new List<MonthlyTaskItem>();
            aylikHedefler = okundu ? hedefler : null;
        }

        // Sol paneli, aylık görevleri yeniden okuyarak çizer.
        //
        // Plan eklendikten/silindikten sonra yalnızca BuildLeftPanel
        // çağrılıyordu; panel elindeki eski listeyle çizildiği için yeni plan
        // görünmüyor, silinen plan ekranda kalıyordu.
        //
        // Hedeflere dokunulmaz: onlar sağ panelde açık duran satırlardan
        // besleniyor, buradan yeniden okumak kullanıcının yazdığını geri alırdı.
        private void SolPaneliYenile()
        {
            List<MonthlyTaskItem> gorevler = null;

            DatabaseUi.Try(this, "This month's plans could not be loaded.",
                () => gorevler = MonthlyTaskService.GetMonthlyTasks(
                    gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture)));

            // Okuma başarısızsa eldeki liste korunur: hata kullanıcıya zaten
            // gösterildi, paneli boşaltmak durumu daha da belirsiz yapardı.
            if (gorevler != null) aylikGorevler = gorevler;

            BuildLeftPanel();
        }

        // Sol ve sağ panel her zaman aynı ayı göstermeli — tek giriş noktası.
        private void AyDegistir(int fark)
        {
            HedefleriKaydet();
            gosterilenAy = gosterilenAy.AddMonths(fark);
            VeriYukle();

            BuildLeftPanel();

            rightPanel.Controls.Clear();
            BuildRightPanel();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "yApp — Monthly View";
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

            // Ayırıcı çizgi ======= bu kısım silinebilir daha sonra kontrol et çünkü gölge efekti ekledik sağ panelin soluna
            Panel ayirici = new Panel();
            ayirici.Location = new Point(519, 0);
            ayirici.Size = new Size(1, this.ClientSize.Height);
            ayirici.BackColor = Theme.MonthlyBorder;
            this.Controls.Add(ayirici);

            this.ResumeLayout();

            VeriYukle();
            BuildLeftPanel();
            BuildRightPanel();
        }


        private void BuildLeftPanel()
        {
            leftPanel.Controls.Clear();
            DateTime bugun = DateTime.Today;
            DateTime gosterilen = new DateTime(gosterilenAy.Year, gosterilenAy.Month, 1);
            CultureInfo trCulture = new CultureInfo("en-US");
            string yearMonth = gosterilen.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            // ── SOL PANEL ARKA PLANI ─────────────────
            //leftPanel.BackColor = Color.FromArgb(108, 120, 104);

            // ── TAKVİM KARTI ─────────────────────────
            Panel takvimCard = new Panel();
            takvimCard.Location = new Point(13, 15);
            //takvimCard.Size = new Size(leftPanel.Width - 20, takvimAlti); //430
            takvimCard.BackColor = Color.FromArgb(245, 242, 235);
            takvimCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            leftPanel.Controls.Add(takvimCard);

            // Kart gölgesi efekti
            takvimCard.Paint += (s, e) =>
            {
                System.Drawing.Drawing2D.GraphicsPath path =
                    new System.Drawing.Drawing2D.GraphicsPath();
                int radius = 12;
                Rectangle rect = new Rectangle(0, 0,
                    takvimCard.Width - 1, takvimCard.Height - 1);
                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                path.CloseAllFigures();
                takvimCard.Region = new Region(path);

                using (Pen pen = new Pen(Color.FromArgb(200, 195, 180), 1))
                    e.Graphics.DrawPath(pen, path);
            };

            // ── AY BAŞLIĞI ───────────────────────────
            Label lblAy = new Label();
            lblAy.Text = gosterilen.ToString("MMMM yyyy", trCulture).ToUpper();
            lblAy.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblAy.ForeColor = Color.FromArgb(72, 83, 68);
            lblAy.Location = new Point(20, 10);
            lblAy.AutoSize = true;
            takvimCard.Controls.Add(lblAy);

            // ── GÜN BAŞLIKLARI ───────────────────────
            string[] gunBasliklari = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            int kareBoyutu = 70;
            int baslangicX = 5;
            int baslangicY = 40;

            // Sol ok butonu — önceki ay
            Button btnOncekiAy = new Button();
            btnOncekiAy.Text = "‹";
            btnOncekiAy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnOncekiAy.Size = new Size(32, 32);
            btnOncekiAy.Location = new Point(420, 12);
            btnOncekiAy.FlatStyle = FlatStyle.Flat;
            btnOncekiAy.FlatAppearance.BorderSize = 0;
            btnOncekiAy.BackColor = Color.FromArgb(200, 195, 180);
            btnOncekiAy.ForeColor = Color.FromArgb(72, 83, 68);
            btnOncekiAy.Cursor = Cursors.Hand;
            btnOncekiAy.Click += (s, e) => AyDegistir(-1);
            takvimCard.Controls.Add(btnOncekiAy);

            // Sağ ok butonu — sonraki ay
            Button btnSonrakiAy = new Button();
            btnSonrakiAy.Text = "›";
            btnSonrakiAy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnSonrakiAy.Size = new Size(32, 32);
            btnSonrakiAy.Location = new Point(460, 12);
            btnSonrakiAy.FlatStyle = FlatStyle.Flat;
            btnSonrakiAy.FlatAppearance.BorderSize = 0;
            btnSonrakiAy.BackColor = Color.FromArgb(200, 195, 180);
            btnSonrakiAy.ForeColor = Color.FromArgb(72, 83, 68);
            btnSonrakiAy.Cursor = Cursors.Hand;
            btnSonrakiAy.Click += (s, e) => AyDegistir(1);
            takvimCard.Controls.Add(btnSonrakiAy);

            // ── AYLIK GÖREVLER ───────────────────────
            var gorevler = aylikGorevler;

            // ── TAKVİM IZGARASI ──────────────────────
            CalendarPanel takvim = new CalendarPanel();
            takvim.Location = new Point(baslangicX, baslangicY);
            takvim.BackColor = Color.FromArgb(245, 242, 235);
            takvim.Month = gosterilen;
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = 4;
            takvim.DayGridTop = 30;
            takvim.DayHeaders = gunBasliklari;
            takvim.HeaderHeight = 20;
            takvim.HeaderFont = new Font("Segoe UI", 8, FontStyle.Bold);
            takvim.HeaderForeColor = Theme.MonthlySubText;
            takvim.DayFont = new Font("Segoe UI", 10);
            takvim.DayLabelHeight = 24;
            takvim.DayBackColor = Color.FromArgb(232, 228, 218);
            takvim.DayForeColor = Theme.MonthlyInk;
            takvim.TodayBackColor = Color.FromArgb(121, 134, 116);
            takvim.SelectionMode = CalendarSelection.None;

            // Her günün altına o güne düşen görevlerin renkli noktaları
            takvim.DayCellCreated += (s, e) =>
            {
                int noktaX = 4;
                int noktaY = e.Cell.Height - 12;

                foreach (var gorev in gorevler)
                {
                    if (!gorev.Days.Contains(e.Day)) continue;

                    Panel nokta = new Panel();
                    nokta.Size = new Size(8, 8);
                    nokta.Location = new Point(noktaX, noktaY);
                    nokta.BackColor = ColorTranslator.FromHtml(gorev.Color);
                    using (GraphicsPath noktaPath = new GraphicsPath())
                    {
                        noktaPath.AddEllipse(0, 0, 8, 8);
                        nokta.Region = new Region(noktaPath);
                    }
                    e.Cell.Controls.Add(nokta);
                    noktaX += 11;
                }
            };

            takvim.Build();
            takvim.Size = new Size(7 * kareBoyutu,
                takvim.DayGridTop + takvim.RowCount * kareBoyutu);
            takvimCard.Controls.Add(takvim);

            int toplamSatir = takvim.RowCount;
            int gunY = baslangicY + 28;

            // ── TAKVİM ALTI ──────────────────────────
            int takvimAlti = gunY + toplamSatir * kareBoyutu + 15;

            // Ayırıcı çizği
            Panel cizgi = new Panel();
            cizgi.Location = new Point(15, takvimAlti + 20);
            cizgi.Size = new Size(leftPanel.Width - 60, 1);
            cizgi.BackColor = Color.FromArgb(200, 195, 180);
            leftPanel.Controls.Add(cizgi);

            // Takvim kartının yüksekliğini değişken aylara göre dinamik ayarla
            takvimCard.Size = new Size(leftPanel.Width - 20, takvimAlti); //430
            

            // ── GÖREV EKLE BUTONU ────────────────────
            Button btnGorevEkle = new Button();
            btnGorevEkle.Text = "+ Add Task";
            btnGorevEkle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnGorevEkle.Size = new Size(130, 34);
            btnGorevEkle.Location = new Point(15, takvimAlti + 30);
            btnGorevEkle.FlatStyle = FlatStyle.Flat;
            btnGorevEkle.FlatAppearance.BorderSize = 0;
            btnGorevEkle.BackColor = Color.FromArgb(121, 134, 116);
            btnGorevEkle.ForeColor = Color.White;
            btnGorevEkle.Cursor = Cursors.Hand;
            btnGorevEkle.Click += (s, e) =>
            {
                using (MonthlyTaskForm form = new MonthlyTaskForm(yearMonth))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        SolPaneliYenile();
                    }
                }
            };
            leftPanel.Controls.Add(btnGorevEkle);

            // ── GÖREV AÇIKLAMALARI ───────────────────
            int aciklamaY = takvimAlti + 75;

            foreach (var gorev in gorevler)
            {
                var gorevKopyasi = gorev;

                Panel noktaAciklama = new Panel();
                noktaAciklama.Size = new Size(12, 12);
                noktaAciklama.Location = new Point(15, aciklamaY + 4);
                noktaAciklama.BackColor = ColorTranslator.FromHtml(gorev.Color);
                System.Drawing.Drawing2D.GraphicsPath path2 =
                    new System.Drawing.Drawing2D.GraphicsPath();
                path2.AddEllipse(0, 0, 12, 12);
                noktaAciklama.Region = new Region(path2);
                leftPanel.Controls.Add(noktaAciklama);

                Label lblGorevAdi = new Label();
                lblGorevAdi.Text = gorev.Title;
                lblGorevAdi.Font = new Font("Segoe UI", 9);
                lblGorevAdi.ForeColor = Color.FromArgb(72, 83, 68);
                lblGorevAdi.Location = new Point(33, aciklamaY);
                lblGorevAdi.AutoSize = true;
                lblGorevAdi.Cursor = Cursors.Hand;

                ContextMenuStrip menu = new ContextMenuStrip();

                ToolStripMenuItem btnSil = new ToolStripMenuItem();
                btnSil.Text = "🗑 Delete";
                btnSil.ForeColor = Theme.Danger;
                btnSil.Click += (s, e) =>
                {
                    DialogResult sonuc = MessageBox.Show(
                        "Delete \"" + gorevKopyasi.Title + "\"?",
                        "Confirm",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (sonuc == DialogResult.Yes
                        && DatabaseUi.Try(this, "The plan could not be deleted.",
                            () => MonthlyTaskService.DeleteMonthlyTask(gorevKopyasi.Id)))
                    {
                        SolPaneliYenile();
                    }
                };

                ToolStripMenuItem btnDuzenle = new ToolStripMenuItem();
                btnDuzenle.Text = "✏ Edit";
                btnDuzenle.Click += (s, e) =>
                {
                    using (MonthlyTaskForm form = new MonthlyTaskForm(yearMonth, gorevKopyasi))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            SolPaneliYenile();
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
            // ── SAĞ TARAF SOL KENAR GÖLGESİ ─────────────
            Panel golgePanel = new Panel();
            golgePanel.Location = new Point(0, 0);
            golgePanel.Size = new Size(18, rightPanel.Height);
            golgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            golgePanel.BackColor = Color.Transparent;
            rightPanel.Controls.Add(golgePanel);

            golgePanel.Paint += (s, e) =>
            {
                using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0),
                        new Point(golgePanel.Width, 0),
                        Color.FromArgb(60, 0, 0, 0),
                        Color.Transparent))
                {
                    e.Graphics.FillRectangle(brush, golgePanel.ClientRectangle);
                }
            };

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "Monthly Goals / Plans";
            lblBaslik.Font = new Font("Segoe Script", 16, FontStyle.Bold);
            lblBaslik.ForeColor = Theme.MonthlyInk;
            lblBaslik.Location = new Point(150, 15);
            lblBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblBaslik);

            // Alt başlık
            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = gosterilenAy.ToString("MMMM yyyy",
                new System.Globalization.CultureInfo("en-US")).ToUpper();
            lblAltBaslik.Font = new Font("Palatino Linotype", 10, FontStyle.Bold | FontStyle.Italic);
            lblAltBaslik.ForeColor = Color.FromArgb(45, 52, 54); // Mürekkep rengi tonu
            lblAltBaslik.Location = new Point(260, 48);
            lblAltBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblAltBaslik);

            // Üst ayırıcı çizgi
            Panel ustCizgi = new Panel();
            ustCizgi.Location = new Point(15, 72);
            ustCizgi.Size = new Size(rightPanel.Width - 30, 1);
            ustCizgi.BackColor = Theme.MonthlyBorder;
            rightPanel.Controls.Add(ustCizgi);

            Button btnOncekiAySag = new Button();
            btnOncekiAySag.Text = "‹";
            btnOncekiAySag.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnOncekiAySag.Size = new Size(32, 32);
            btnOncekiAySag.Location = new Point(20, 30);
            btnOncekiAySag.FlatStyle = FlatStyle.Flat;
            btnOncekiAySag.FlatAppearance.BorderSize = 0;
            btnOncekiAySag.BackColor = Color.FromArgb(240, 235, 220);
            btnOncekiAySag.ForeColor = Theme.MonthlyInk;
            btnOncekiAySag.Cursor = Cursors.Hand;
            btnOncekiAySag.Click += (s, e) => AyDegistir(-1);
            rightPanel.Controls.Add(btnOncekiAySag);

            // Sağ ok butonu
            Button btnSonrakiAySag = new Button();
            btnSonrakiAySag.Text = "›";
            btnSonrakiAySag.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnSonrakiAySag.Size = new Size(32, 32);
            btnSonrakiAySag.Location = new Point(510, 30);
            btnSonrakiAySag.FlatStyle = FlatStyle.Flat;
            btnSonrakiAySag.FlatAppearance.BorderSize = 0;
            btnSonrakiAySag.BackColor = Color.FromArgb(240, 235, 220);
            btnSonrakiAySag.ForeColor = Theme.MonthlyInk;
            btnSonrakiAySag.Cursor = Cursors.Hand;
            btnSonrakiAySag.Click += (s, e) => AyDegistir(1);
            rightPanel.Controls.Add(btnSonrakiAySag);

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
            aktifYearMonth = gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            hedefSatirlari.Clear();

            // Hedefler okunamadıysa satır kurulmuyor. Kurulsaydı boş satırlar
            // odak değişiminde kaydedilip kayıtlı hedeflerin üzerine yazardı.
            if (aylikHedefler == null)
            {
                Label lblOkunamadi = new Label();
                lblOkunamadi.Text = "Your monthly goals could not be loaded.\r\n"
                    + "Nothing was changed — close this window and try again.";
                lblOkunamadi.Font = new Font("Segoe UI", 10);
                lblOkunamadi.ForeColor = Theme.MonthlySubText;
                lblOkunamadi.Location = new Point(20, 20);
                lblOkunamadi.AutoSize = true;
                icPanel.Controls.Add(lblOkunamadi);
                icPanel.Height = 80;
                return;
            }

            List<GoalService.GoalItem> kayitliHedefler = aylikHedefler;

            // 15 satır başlangıç
            int satirSayisi = Math.Max(15, kayitliHedefler.Count + 1);
            int satirYuksekligi = 38;

            for (int i = 0; i < satirSayisi; i++)
            {
                string metin = i < kayitliHedefler.Count ? kayitliHedefler[i].Title : "";
                bool tamamlandi = i < kayitliHedefler.Count && kayitliHedefler[i].IsCompleted;
                SatirEkle(icPanel, i, metin, tamamlandi, satirYuksekligi);
            }

            // İç panel yüksekliğini ayarla
            icPanel.Height = satirSayisi * satirYuksekligi + 10;
        }

        private void SatirEkle(Panel icPanel, int index, string metin, bool tamamlandi, int satirYuksekligi)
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

            HedefSatiri satir = new HedefSatiri();
            satir.Metin = txtHedef;
            satir.Tamamlandi = chkTamamla;
            hedefSatirlari.Add(satir);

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

                HedefleriKaydet();
            };

            // Son satıra yazılınca yeni satır ekle
            txtHedef.TextChanged += (s, e) =>
            {
                // Bu son satır mı?
                if (index == hedefSatirlari.Count - 1
                    && !string.IsNullOrEmpty(txtHedef.Text))
                {
                    SatirEkle(icPanel, index + 1, "", false, satirYuksekligi);
                    icPanel.Height += satirYuksekligi;

                    // ScrollPanel'i yeni yüksekliği tanıması için yenile
                    Panel scrollPanel = icPanel.Parent as Panel;
                    if (scrollPanel != null)
                    {
                        scrollPanel.AutoScrollMinSize = new Size(0, icPanel.Height);
                        scrollPanel.Invalidate();
                    }
                }
            };

            // Kayıt her tuş vuruşunda değil, satırdan çıkılınca yapılır.
            txtHedef.Leave += (s, e) => HedefleriKaydet();
        }

        // sessiz: form kapanırken kullanılıyor — orada hata mesajı yerine
        // "yine de kapatılsın mı?" sorusu soruluyor, iki pencere üst üste gelmesin.
        private bool HedefleriKaydet(bool sessiz = false)
        {
            if (string.IsNullOrEmpty(aktifYearMonth) || hedefSatirlari.Count == 0)
                return true;

            List<GoalService.GoalItem> hedefler = new List<GoalService.GoalItem>();
            foreach (HedefSatiri satir in hedefSatirlari)
            {
                GoalService.GoalItem item = new GoalService.GoalItem();
                item.Title = satir.Metin.Text;
                item.IsCompleted = satir.Tamamlandi.Checked;
                hedefler.Add(item);
            }

            if (sessiz)
            {
                try
                {
                    GoalService.SaveGoals(aktifYearMonth, hedefler);
                    return true;
                }
                catch (DatabaseException)
                {
                    return false;
                }
            }

            return DatabaseUi.Try(this, "Your monthly goals could not be saved.",
                () => GoalService.SaveGoals(aktifYearMonth, hedefler));
        }

        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            leftPanel.BackColor = Theme.Background;
            rightPanel.BackColor = Color.FromArgb(255, 252, 240);
        }
    }

}

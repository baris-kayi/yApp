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

        // Kırpılan plan adlarının tamamını gösteren ipucu. Tek örnek.
        private readonly ToolTip ipucu = new ToolTip();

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

            this.FormClosed += (s, e) => ipucu.Dispose();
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

            Kirpma.Temizle(ipucu, rightPanel);
            BuildRightPanel();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "yApp — Monthly View";
            FormOlcusu.Uygula(this, 1100, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── SOL PANEL ────────────────────────────
            leftPanel = new Panel();
            leftPanel.Location = Olcek.P(new Point(0, 0));
            leftPanel.Size = new Size(Olcek.P(520), this.ClientSize.Height);
            leftPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            this.Controls.Add(leftPanel);

            // ── SAĞ PANEL ────────────────────────────
            rightPanel = new Panel();
            rightPanel.Location = Olcek.P(new Point(520, 0));
            rightPanel.Size = new Size(this.ClientSize.Width - Olcek.P(520), this.ClientSize.Height);
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            this.Controls.Add(rightPanel);

            // Ayırıcı çizgi ======= bu kısım silinebilir daha sonra kontrol et çünkü gölge efekti ekledik sağ panelin soluna
            Panel ayirici = new Panel();
            ayirici.Location = Olcek.P(new Point(519, 0));
            ayirici.Size = new Size(Olcek.P(1), this.ClientSize.Height);
            ayirici.BackColor = Theme.MonthlyBorder;
            this.Controls.Add(ayirici);

            this.ResumeLayout();

            VeriYukle();
            BuildLeftPanel();
            BuildRightPanel();
        }


        private void BuildLeftPanel()
        {
            Kirpma.Temizle(ipucu, leftPanel);
            DateTime bugun = DateTime.Today;
            DateTime gosterilen = new DateTime(gosterilenAy.Year, gosterilenAy.Month, 1);
            string yearMonth = gosterilen.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            // ── SOL PANEL ARKA PLANI ─────────────────

            // ── TAKVİM KARTI ─────────────────────────
            Panel takvimCard = new Panel();
            takvimCard.Location = Olcek.P(new Point(13, 15));
            //takvimCard.Size = new Size(leftPanel.Width - Olcek.P(20), takvimAlti); //430
            takvimCard.BackColor = Theme.MonthlyCard;
            takvimCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            leftPanel.Controls.Add(takvimCard);

            // Kart gölgesi efekti
            takvimCard.Paint += (s, e) =>
            {
                int radius = Olcek.P(12);
                Rectangle rect = new Rectangle(0, 0,
                    takvimCard.Width - 1, takvimCard.Height - 1);

                // Yol her çizimde yeniden kuruluyor ama atılmıyordu:
                // sonlandırıcıya kalıyordu. Region'ı atmıyoruz, onun
                // sahibi kontrol (ayarlayıcı eskisini kendi atıyor).
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                    path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                    path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
                    path.CloseAllFigures();
                    takvimCard.Region = new Region(path);

                    using (Pen pen = new Pen(Theme.Border, 1))
                        e.Graphics.DrawPath(pen, path);
                }
            };

            // ── AY BAŞLIĞI ───────────────────────────
            Label lblAy = new Label();
            lblAy.Text = gosterilen.ToString("MMMM yyyy", Kultur.Arayuz).ToUpper();
            lblAy.Font = Yazi.AltBaslik;
            lblAy.ForeColor = Theme.MonthlyInk;
            lblAy.Location = Olcek.P(new Point(20, 10));
            lblAy.AutoSize = true;
            takvimCard.Controls.Add(lblAy);

            // ── GÜN BAŞLIKLARI ───────────────────────
            string[] gunBasliklari = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            int kareBoyutu = Olcek.P(70);
            int baslangicX = Olcek.P(5);
            int baslangicY = Olcek.P(40);

            // Sol ok butonu — önceki ay
            Button btnOncekiAy = new Button();
            btnOncekiAy.Text = "‹";
            btnOncekiAy.Font = Yazi.Simge;
            btnOncekiAy.Size = Olcek.P(new Size(32, 32));
            btnOncekiAy.Location = Olcek.P(new Point(420, 12));
            btnOncekiAy.FlatStyle = FlatStyle.Flat;
            btnOncekiAy.FlatAppearance.BorderSize = 0;
            btnOncekiAy.BackColor = Theme.Border;
            btnOncekiAy.ForeColor = Theme.MonthlyInk;
            btnOncekiAy.Cursor = Cursors.Hand;
            btnOncekiAy.Click += (s, e) => AyDegistir(-1);
            takvimCard.Controls.Add(btnOncekiAy);

            // Sağ ok butonu — sonraki ay
            Button btnSonrakiAy = new Button();
            btnSonrakiAy.Text = "›";
            btnSonrakiAy.Font = Yazi.Simge;
            btnSonrakiAy.Size = Olcek.P(new Size(32, 32));
            btnSonrakiAy.Location = Olcek.P(new Point(460, 12));
            btnSonrakiAy.FlatStyle = FlatStyle.Flat;
            btnSonrakiAy.FlatAppearance.BorderSize = 0;
            btnSonrakiAy.BackColor = Theme.Border;
            btnSonrakiAy.ForeColor = Theme.MonthlyInk;
            btnSonrakiAy.Cursor = Cursors.Hand;
            btnSonrakiAy.Click += (s, e) => AyDegistir(1);
            takvimCard.Controls.Add(btnSonrakiAy);

            // ── AYLIK GÖREVLER ───────────────────────
            var gorevler = aylikGorevler;

            // ── TAKVİM IZGARASI ──────────────────────
            CalendarPanel takvim = new CalendarPanel();
            takvim.Location = new Point(baslangicX, baslangicY);
            takvim.BackColor = Theme.MonthlyCard;
            takvim.Month = gosterilen;
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = Olcek.P(4);
            takvim.DayGridTop = Olcek.P(30);
            takvim.DayHeaders = gunBasliklari;
            takvim.HeaderHeight = Olcek.P(20);
            takvim.HeaderFont = Yazi.Etiket;
            takvim.HeaderForeColor = Theme.MonthlySubText;
            takvim.DayFont = Yazi.Govde;
            takvim.DayLabelHeight = 24;
            takvim.DayBackColor = Theme.MonthlyDay;
            takvim.DayForeColor = Theme.MonthlyInk;
            takvim.TodayBackColor = Theme.MonthlyToday;
            takvim.SelectionMode = CalendarSelection.None;

            // Her günün altına o güne düşen görevlerin renkli noktaları
            takvim.DayCellCreated += (s, e) =>
            {
                int noktaX = Olcek.P(4);
                int noktaY = e.Cell.Height - Olcek.P(12);

                foreach (var gorev in gorevler)
                {
                    if (!gorev.Days.Contains(e.Day)) continue;

                    Panel nokta = new Panel();
                    nokta.Size = Olcek.P(new Size(8, 8));
                    nokta.Location = new Point(noktaX, noktaY);
                    nokta.BackColor = ColorTranslator.FromHtml(gorev.Color);
                    using (GraphicsPath noktaPath = new GraphicsPath())
                    {
                        noktaPath.AddEllipse(0, 0, Olcek.P(8), Olcek.P(8));
                        nokta.Region = new Region(noktaPath);
                    }
                    e.Cell.Controls.Add(nokta);
                    noktaX += Olcek.P(11);
                }
            };

            takvim.Build();
            takvim.Size = new Size(7 * kareBoyutu,
                takvim.DayGridTop + takvim.RowCount * kareBoyutu);
            takvimCard.Controls.Add(takvim);

            int toplamSatir = takvim.RowCount;
            int gunY = baslangicY + Olcek.P(28);

            // ── TAKVİM ALTI ──────────────────────────
            int takvimAlti = gunY + toplamSatir * kareBoyutu + Olcek.P(15);

            // Ayırıcı çizği
            Panel cizgi = new Panel();
            cizgi.Location = new Point(Olcek.P(15), takvimAlti + Olcek.P(20));
            cizgi.Size = new Size(leftPanel.Width - Olcek.P(60), Olcek.P(1));
            cizgi.BackColor = Theme.Border;
            leftPanel.Controls.Add(cizgi);

            // Takvim kartının yüksekliğini değişken aylara göre dinamik ayarla
            takvimCard.Size = new Size(leftPanel.Width - Olcek.P(20), takvimAlti); //430
            

            // ── GÖREV EKLE BUTONU ────────────────────
            Button btnGorevEkle = new Button();
            btnGorevEkle.Text = "+ Add Task";
            btnGorevEkle.Font = Yazi.KucukKalin;
            btnGorevEkle.Size = Olcek.P(new Size(130, 34));
            btnGorevEkle.Location = new Point(Olcek.P(15), takvimAlti + Olcek.P(30));
            btnGorevEkle.FlatStyle = FlatStyle.Flat;
            btnGorevEkle.FlatAppearance.BorderSize = 0;
            btnGorevEkle.BackColor = Theme.MonthlyToday;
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
            int aciklamaY = takvimAlti + Olcek.P(75);

            foreach (var gorev in gorevler)
            {
                var gorevKopyasi = gorev;

                Panel noktaAciklama = new Panel();
                noktaAciklama.Size = Olcek.P(new Size(12, 12));
                noktaAciklama.Location = new Point(Olcek.P(15), aciklamaY + Olcek.P(4));
                noktaAciklama.BackColor = ColorTranslator.FromHtml(gorev.Color);
                using (GraphicsPath path2 = new GraphicsPath())
                {
                    path2.AddEllipse(0, 0, Olcek.P(12), Olcek.P(12));
                    noktaAciklama.Region = new Region(path2);
                }
                leftPanel.Controls.Add(noktaAciklama);

                Label lblGorevAdi = new Label();
                lblGorevAdi.Font = Yazi.Kucuk;
                lblGorevAdi.ForeColor = Theme.MonthlyInk;
                lblGorevAdi.Location = new Point(Olcek.P(33), aciklamaY);
                lblGorevAdi.AutoSize = true;
                lblGorevAdi.Cursor = Cursors.Hand;

                // AutoSize olduğu için uzun başlık kesilmiyor, büyüyüp
                // panelin dışına taşıyor. Ölçüldü: 79 harflik bir başlıkta
                // sağ kenar 470px, panel 520px — payı 50px. Kutuyu
                // sabitlemek yerine metin kısaltılıyor; etiket tıklanabilir
                // (sağ tık menüsü) ve sabit geniş bir kutu boş alana
                // tıklayınca da menüyü açardı.
                Kirpma.MetniSigdir(ipucu, lblGorevAdi, gorev.Title,
                    leftPanel.Width - 33 - 12);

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
                aciklamaY += Olcek.P(25);
            }
        }

        private void BuildRightPanel()
        {
            // ── SAĞ TARAF SOL KENAR GÖLGESİ ─────────────
            Panel golgePanel = new Panel();
            golgePanel.Location = Olcek.P(new Point(0, 0));
            golgePanel.Size = new Size(Olcek.P(18), rightPanel.Height);
            golgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            golgePanel.BackColor = Color.Transparent;
            rightPanel.Controls.Add(golgePanel);

            golgePanel.Paint += (s, e) =>
            {
                using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        Olcek.P(new Point(0, 0)),
                        new Point(golgePanel.Width, 0),
                        Theme.Golge,
                        Color.Transparent))
                {
                    e.Graphics.FillRectangle(brush, golgePanel.ClientRectangle);
                }
            };

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "Monthly Goals / Plans";
            lblBaslik.Font = Yazi.Gosterim;
            lblBaslik.ForeColor = Theme.MonthlyInk;
            lblBaslik.Location = Olcek.P(new Point(150, 15));
            lblBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblBaslik);

            // Alt başlık
            Label lblAltBaslik = new Label();
            lblAltBaslik.Text = gosterilenAy.ToString("MMMM yyyy",
                Kultur.Arayuz).ToUpper();
            lblAltBaslik.Font = Yazi.GosterimAlt;
            lblAltBaslik.ForeColor = Theme.NoteSubInk; // Mürekkep rengi tonu
            lblAltBaslik.Location = Olcek.P(new Point(260, 48));
            lblAltBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblAltBaslik);

            // Üst ayırıcı çizgi
            Panel ustCizgi = new Panel();
            ustCizgi.Location = Olcek.P(new Point(15, 72));
            ustCizgi.Size = new Size(rightPanel.Width - Olcek.P(30), Olcek.P(1));
            ustCizgi.BackColor = Theme.MonthlyBorder;
            rightPanel.Controls.Add(ustCizgi);

            Button btnOncekiAySag = new Button();
            btnOncekiAySag.Text = "‹";
            btnOncekiAySag.Font = Yazi.Simge;
            btnOncekiAySag.Size = Olcek.P(new Size(32, 32));
            btnOncekiAySag.Location = Olcek.P(new Point(20, 30));
            btnOncekiAySag.FlatStyle = FlatStyle.Flat;
            btnOncekiAySag.FlatAppearance.BorderSize = 0;
            btnOncekiAySag.BackColor = Theme.MonthlyNavButton;
            btnOncekiAySag.ForeColor = Theme.MonthlyInk;
            btnOncekiAySag.Cursor = Cursors.Hand;
            btnOncekiAySag.Click += (s, e) => AyDegistir(-1);
            rightPanel.Controls.Add(btnOncekiAySag);

            // Sağ ok butonu
            Button btnSonrakiAySag = new Button();
            btnSonrakiAySag.Text = "›";
            btnSonrakiAySag.Font = Yazi.Simge;
            btnSonrakiAySag.Size = Olcek.P(new Size(32, 32));
            btnSonrakiAySag.Location = Olcek.P(new Point(510, 30));
            btnSonrakiAySag.FlatStyle = FlatStyle.Flat;
            btnSonrakiAySag.FlatAppearance.BorderSize = 0;
            btnSonrakiAySag.BackColor = Theme.MonthlyNavButton;
            btnSonrakiAySag.ForeColor = Theme.MonthlyInk;
            btnSonrakiAySag.Cursor = Cursors.Hand;
            btnSonrakiAySag.Click += (s, e) => AyDegistir(1);
            rightPanel.Controls.Add(btnSonrakiAySag);

            // ── KAYDIRILAN ALAN ──────────────────────
            Panel scrollPanel = new Panel();
            //this.ActiveControl = null;
            scrollPanel.Location = Olcek.P(new Point(10, 82));
            scrollPanel.Size = new Size(rightPanel.Width - Olcek.P(20), rightPanel.Height - Olcek.P(92));
            scrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scrollPanel.BackColor = Theme.NotePaper;
            scrollPanel.AutoScroll = true;
            rightPanel.Controls.Add(scrollPanel);

            // ── İÇ PANEL (satırlar buraya eklenecek) ──
            Panel icPanel = new Panel();
            icPanel.Location = Olcek.P(new Point(0, 0));
            icPanel.Width = scrollPanel.Width - 20;
            icPanel.BackColor = Theme.NotePaper;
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
                lblOkunamadi.Font = Yazi.Govde;
                lblOkunamadi.ForeColor = Theme.MonthlySubText;
                lblOkunamadi.Location = Olcek.P(new Point(20, 20));
                lblOkunamadi.AutoSize = true;
                icPanel.Controls.Add(lblOkunamadi);
                icPanel.Height = Olcek.P(80);
                return;
            }

            List<GoalService.GoalItem> kayitliHedefler = aylikHedefler;

            // 15 satır başlangıç
            int satirSayisi = Math.Max(15, kayitliHedefler.Count + 1);
            int satirYuksekligi = Olcek.P(38);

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
            altCizgi.Location = new Point(0, satirY + satirYuksekligi - Olcek.P(1));
            altCizgi.Size = new Size(icPanel.Width, Olcek.P(1));
            altCizgi.BackColor = Theme.NoteLine;
            altCizgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(altCizgi);

            // Satır numarası
            Label lblNo = new Label();
            lblNo.Text = (index + 1).ToString();
            lblNo.Font = Yazi.Mikro;
            lblNo.ForeColor = Theme.NoteLine;
            lblNo.Size = new Size(Olcek.P(25), satirYuksekligi - Olcek.P(2));
            lblNo.Location = new Point(Olcek.P(5), satirY + Olcek.P(2));
            lblNo.TextAlign = ContentAlignment.MiddleCenter;
            icPanel.Controls.Add(lblNo);

            // Hedef yazı kutusu
            TextBox txtHedef = new TextBox();
            txtHedef.Font = Yazi.Govde;
            txtHedef.Location = new Point(Olcek.P(35), satirY + Olcek.P(6));
            txtHedef.Size = new Size(icPanel.Width - Olcek.P(75), Olcek.P(24));
            txtHedef.BorderStyle = BorderStyle.None;
            txtHedef.BackColor = Theme.NotePaper;
            txtHedef.ForeColor = tamamlandi
                ? Theme.NoteDone
                : Theme.NoteInk;
            txtHedef.Text = metin;
            txtHedef.ReadOnly = tamamlandi;
            txtHedef.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(txtHedef);

            // Uygulama açılışında üstü çizili efekti uygula
            if (tamamlandi)
            {
                txtHedef.Font = Yazi.GovdeCizili;
                txtHedef.ForeColor = Theme.NoteDone;
            }
            else
            {
                txtHedef.Font = Yazi.Govde;
                txtHedef.ForeColor = Theme.NoteInk;
            }

            // Tik kutucuğu
            CheckBox chkTamamla = new CheckBox();
            chkTamamla.Size = Olcek.P(new Size(20, 20));
            chkTamamla.Location = new Point(icPanel.Width - Olcek.P(30), satirY + Olcek.P(9));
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
                    ? Theme.NoteDone
                    : Theme.NoteInk;
                txtHedef.ReadOnly = isChecked;

                if (isChecked)
                {
                    // Üstü çizili efekt için font güncelle
                    txtHedef.Font = Yazi.GovdeCizili;
                }
                else
                {
                    txtHedef.Font = Yazi.Govde;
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
            rightPanel.BackColor = Theme.NotePaper;
        }
    }

}

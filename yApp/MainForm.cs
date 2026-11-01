using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;


namespace yApp.Forms
{
    public partial class MainForm : Form
    {
        // Tema renkleri
        // Ana renkler — istediğin rengi buradan değiştir

        private Panel contentPanel;
        private Panel headerPanel;
        private Panel headerContainer; 
        private Label lblSaat;
        private Timer saatTimer;
        private Label lblHosgeldin;

        // Haftalık görünümde gösterilen haftanın pazartesisi.
        private DateTime gosterilenHaftaBasi = HaftaBasi(DateTime.Today);

        // Gece yarısını saatin tıkırtısından yakalamak için.
        private DateTime sonGorulenGun = DateTime.Today;

        public MainForm()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();
            BuildWeekView();
            StartClock();

        }

        private void MainForm_Load(object sender, EventArgs e) { }

        private void StartClock()
        {
            saatTimer = new Timer();
            saatTimer.Interval = 1000;
            saatTimer.Tick += (s, e) =>
            {
                if (lblSaat != null)
                    lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");

                GunDegistiyseYenile();
            };
            saatTimer.Start();

            this.FormClosed += (s, e) =>
            {
                saatTimer.Stop();
                saatTimer.Dispose();
            };
        }

        // Uygulama gece boyunca açık kalırsa "TODAY" rozeti ve bugünün
        // vurgusu dünkü kolonda kalıyordu: saat ilerliyor ama hafta bir
        // daha çizilmiyordu.
        private void GunDegistiyseYenile()
        {
            if (sonGorulenGun == DateTime.Today) return;

            // İçinde bulunulan haftaya bakılıyorduysa yeni haftaya geçilir;
            // başka bir haftadaysa orada kalınır, yalnızca yeniden çizilir.
            bool buHaftadaydi = gosterilenHaftaBasi == HaftaBasi(sonGorulenGun);
            sonGorulenGun = DateTime.Today;

            if (buHaftadaydi)
                gosterilenHaftaBasi = HaftaBasi(sonGorulenGun);

            BuildWeekView();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "yApp";
            this.Size = new Size(1300, 750);
            this.MinimumSize = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Theme.Background;

            // ── HEADER CONTAINER (şeffaf, boydan boya) ──
            headerContainer = new Panel();
            headerContainer.Dock = DockStyle.Top;
            headerContainer.Height = 80;
            headerContainer.BackColor = Theme.Background;

            // ── HEADER ŞERİDİ (daraltılmış, sağa dayalı) ──
            headerPanel = new Panel();
            headerPanel.Size = new Size(800, 80);
            headerPanel.Location = new Point(455, 5);
            headerPanel.BackColor = Theme.Header;
            headerContainer.Controls.Add(headerPanel);

            // ── LOGO (header dışında sol üstte) ──────────
            try
            {
                PictureBox pbLogo = new PictureBox();
                pbLogo.Size = new Size(120, 90);
                pbLogo.Location = new Point(2,0);
                pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
                pbLogo.BackColor = Color.Transparent;
                pbLogo.Image = Image.FromFile(
                    System.IO.Path.Combine(Application.StartupPath, "yapp.png"));
                headerContainer.Controls.Add(pbLogo);
            }
            catch { }

            // ── CONTENT ──────────────────────────────────
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.BackColor = Theme.Background;
            contentPanel.Padding = new Padding(10);

            this.Controls.Add(contentPanel);
            this.Controls.Add(headerContainer);

            this.ResumeLayout();
            BuildHeader();
        }

        private void BuildHeader()
        {
            // ── SAAT ─────────────────────────────────
            lblSaat = new Label();
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");
            lblSaat.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblSaat.ForeColor = Color.White;
            lblSaat.AutoSize = true;
            //lblSaat.Location = new Point(15, 18);
            headerPanel.Controls.Add(lblSaat);

            // ── AY BUTONU ────────────────────────────
            Button btnMonth = new Button();
            btnMonth.Name = "btnMonth";
            btnMonth.Text = DateTime.Now.ToString("MMMM yyyy",
                new CultureInfo("en-US")).ToUpper();
            btnMonth.Font = new Font("Trebuchet MS", 12, FontStyle.Bold);
            btnMonth.Size = new Size(140, 36);
            btnMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMonth.FlatStyle = FlatStyle.Flat;
            btnMonth.FlatAppearance.BorderSize = 2;
            btnMonth.FlatAppearance.BorderColor = Color.White;
            btnMonth.BackColor = Theme.Accent;
            btnMonth.ForeColor = Color.White;
            btnMonth.Cursor = Cursors.Hand;
            btnMonth.Click += BtnMonth_Click;
            headerPanel.Controls.Add(btnMonth);

            // ── YENİ GÖREV BUTONU ────────────────────
            Button btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Task";
            btnAdd.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
            btnAdd.Size = new Size(120, 36);
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.BackColor = Theme.Accent;
            btnAdd.ForeColor = Color.White;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += BtnAdd_Click;
            headerPanel.Controls.Add(btnAdd);

            // ── PROFİL BUTONU ────────────────────────
            Button btnProfil = new Button();
            btnProfil.Name = "btnProfil";
            btnProfil.Text = "👤";
            btnProfil.Font = new Font("Segoe UI", 20);
            btnProfil.Size = new Size(45, 45);
            btnProfil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProfil.FlatStyle = FlatStyle.Flat;
            btnProfil.FlatAppearance.BorderSize = 3;
            btnProfil.FlatAppearance.BorderColor = Theme.Header; 
            btnProfil.BackColor = Color.Transparent;
            btnProfil.ForeColor = Theme.Header;
            btnProfil.Cursor = Cursors.Hand;
            btnProfil.Click += BtnProfil_Click;
            headerContainer.Controls.Add(btnProfil);

            // Hoşgeldin yazısı
            lblHosgeldin = new Label();
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Text = "Good day!";
            lblHosgeldin.Font = new Font("Georgia", 11, FontStyle.Italic);
            lblHosgeldin.ForeColor = Color.White;
            lblHosgeldin.AutoSize = true;
            lblHosgeldin.Location = new Point(10, 20);  
            headerPanel.Controls.Add(lblHosgeldin);  

            // Butonların konumlarını form göründükten sonra ayarla  
            this.Shown += (s, e) =>
            {
                btnProfil.Location = new Point(140, 24); //headerPanel.Width - 55
                btnAdd.Location = new Point(headerPanel.Width - 150, 15);
                btnMonth.Location = new Point(headerPanel.Width - 300, 15);
                lblSaat.Location = new Point(headerPanel.Width - 415, 18);
                HosgeldinGuncelle();
            };
        }      

        private void BuildWeekView()
        {
            contentPanel.Controls.Clear();

            DateTime bugun = DateTime.Today;
            DateTime haftaBaslangic = gosterilenHaftaBasi;
            CultureInfo enUs = new CultureInfo("en-US");

            string[] gunIsimleri = { "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday", "Sunday" };

            int kolonGenisligi = (contentPanel.Width - 30) / 7;

            // Gün kolonları gezinme çubuğunun altından başlar.
            int kolonUst = 52;

            // Yedi günün görevleri tek blokta okunur. Gün gün okunsaydı
            // veritabanı okunamadığında kullanıcı yedi ayrı hata penceresiyle
            // karşılaşırdı; ayrıca hatada hafta boş ama düzgün çizilir.
            List<yappItem>[] gunlukGorevler = new List<yappItem>[7];
            bool gorevlerOkundu = DatabaseUi.Try(this, "Your tasks could not be loaded.",
                () =>
                {
                    for (int g = 0; g < 7; g++)
                        gunlukGorevler[g] = TaskService.GetTasksByDay(haftaBaslangic.AddDays(g));
                });

            if (!gorevlerOkundu)
            {
                for (int g = 0; g < 7; g++)
                    gunlukGorevler[g] = new List<yappItem>();
            }

            // Haftanın ilerlemesi okunan listeden sayılıyor; ek sorgu yok.
            // Tekrarlayan görev haftada kaç güne düşüyorsa o kadar sayılır:
            // ölçülen şey o haftanın iş yükü.
            int haftaToplam = 0;
            int haftaBiten = 0;
            for (int g = 0; g < 7; g++)
            {
                haftaToplam += gunlukGorevler[g].Count;
                foreach (yappItem gorev in gunlukGorevler[g])
                    if (gorev.IsCompleted) haftaBiten++;
            }

            BuildWeekNav(haftaBaslangic, enUs, haftaBiten, haftaToplam);

            for (int i = 0; i < 7; i++)
            {
                DateTime gun = haftaBaslangic.AddDays(i);
                bool bugunMu = gun.Date == bugun.Date;

                int gunToplam = gunlukGorevler[i].Count;
                int gunBiten = 0;
                foreach (yappItem g in gunlukGorevler[i])
                    if (g.IsCompleted) gunBiten++;

                // ── GÜN KOLONU ──────────────────────────
                Panel gunPanel = new Panel();
                gunPanel.Location = new Point(i * kolonGenisligi + 10, kolonUst);
                gunPanel.Size = new Size(kolonGenisligi - 5,
                    contentPanel.Height - kolonUst - 20);
                gunPanel.BackColor = bugunMu
                    ? Theme.TodayColumn
                    : Color.White;
                gunPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

                // Kolon sağ kenarı ayırıcı çizgi
                gunPanel.Paint += (s, e) =>
                {
                    using (Pen pen = new Pen(Theme.Border, 1))
                        e.Graphics.DrawLine(pen,
                            gunPanel.Width - 1, 0,
                            gunPanel.Width - 1, gunPanel.Height);
                };

                contentPanel.Controls.Add(gunPanel);

                // ── GÜN BAŞLIĞI ─────────────────────────
                Panel baslikPanel = new Panel();
                baslikPanel.Dock = DockStyle.Top;
                baslikPanel.Height = 60;
                baslikPanel.BackColor = bugunMu
                    ? Theme.Accent //clrYesil 
                    : Theme.DayHeader;
                gunPanel.Controls.Add(baslikPanel);

                // Gün adı
                Label lblGunAdi = new Label();
                lblGunAdi.Text = gunIsimleri[i];
                lblGunAdi.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblGunAdi.ForeColor = bugunMu
                    ? Color.White
                    : Theme.TaskSubText;
                lblGunAdi.Location = new Point(8, 8);
                lblGunAdi.AutoSize = true;
                baslikPanel.Controls.Add(lblGunAdi);

                // Tarih
                Label lblTarih = new Label();
                lblTarih.Text = gun.ToString("dd MMM", enUs);
                lblTarih.Font = new Font("Georgia", 13, FontStyle.Bold);
                lblTarih.ForeColor = bugunMu
                    ? Color.White
                    : Theme.DayHeaderText;
                lblTarih.Location = new Point(8, 26);
                lblTarih.AutoSize = true;
                baslikPanel.Controls.Add(lblTarih);

                // Bugün rozeti
                if (bugunMu)
                {
                    Label lblBugun = new Label();
                    lblBugun.Text = "TODAY";
                    lblBugun.Font = new Font("Segoe UI", 7, FontStyle.Bold);
                    lblBugun.ForeColor = Color.White;
                    lblBugun.BackColor = Theme.TodayBadge;
                    lblBugun.AutoSize = true;
                    lblBugun.Location = new Point(kolonGenisligi - 70, 8);
                    lblBugun.Padding = new Padding(4, 2, 4, 2);
                    baslikPanel.Controls.Add(lblBugun);
                }

                // Günün sayacı. Görev yoksa yazılmıyor: boş kolonda "0/0"
                // gürültüden başka bir şey değil.
                if (gunToplam > 0)
                {
                    Label lblSayac = new Label();
                    lblSayac.Text = gunBiten + "/" + gunToplam;
                    lblSayac.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                    lblSayac.ForeColor = bugunMu
                        ? Color.White
                        : Theme.DayHeaderText;
                    lblSayac.Size = new Size(60, 16);
                    lblSayac.Location = new Point(gunPanel.Width - 66, 36);
                    lblSayac.TextAlign = ContentAlignment.MiddleRight;
                    baslikPanel.Controls.Add(lblSayac);
                }

                // ── GÖREVLER PANELİ ──────────────────────
                Panel gorevlerPanel = new Panel();
                gorevlerPanel.Location = new Point(0, 65);
                gorevlerPanel.Size = new Size(gunPanel.Width, gunPanel.Height - 65);
                gorevlerPanel.AutoScroll = true;
                gorevlerPanel.BackColor = Color.Transparent;
                gunPanel.Controls.Add(gorevlerPanel);

                // Görevleri yükle
                List<yappItem> gorevler = gunlukGorevler[i];
                int gorevY = 8;

                foreach (yappItem gorev in gorevler)
                {
                    Panel gorevKart = CreateDayTaskCard(gorev, gun, kolonGenisligi - 20);
                    gorevKart.Location = new Point(5, gorevY);
                    gorevlerPanel.Controls.Add(gorevKart);
                    gorevY += gorevKart.Height + 6;
                }
            }
        }

        // Hafta gezinme çubuğu — gün kolonlarının üstünde durur.
        //
        // Görev takvimden herhangi bir güne eklenebiliyordu ama görünüm her
        // zaman içinde bulunulan haftayı çiziyordu: başka bir haftaya eklenen
        // göreve ulaşmanın yolu yoktu.
        private void BuildWeekNav(DateTime haftaBaslangic, CultureInfo kultur,
            int biten, int toplam)
        {
            Panel navPanel = new Panel();
            navPanel.Location = new Point(10, 8);
            navPanel.Size = new Size(contentPanel.Width - 30, 36);
            navPanel.BackColor = Theme.Background;
            contentPanel.Controls.Add(navPanel);

            int etiketGenisligi = 210;
            int grupGenisligi = 32 + 6 + etiketGenisligi + 6 + 32;
            int grupX = (navPanel.Width - grupGenisligi) / 2;

            Button btnOnceki = HaftaOkButonu("‹", grupX, navPanel);
            btnOnceki.Click += (s, e) => HaftaDegistir(-1);

            Label lblHafta = new Label();
            lblHafta.Text = haftaBaslangic.ToString("dd MMM", kultur) + "  –  "
                + haftaBaslangic.AddDays(6).ToString("dd MMM yyyy", kultur);
            lblHafta.Font = new Font("Georgia", 13, FontStyle.Bold);
            lblHafta.ForeColor = Theme.Text;
            lblHafta.Size = new Size(etiketGenisligi, 30);
            lblHafta.Location = new Point(grupX + 38, 3);
            lblHafta.TextAlign = ContentAlignment.MiddleCenter;
            navPanel.Controls.Add(lblHafta);

            Button btnSonraki = HaftaOkButonu("›",
                grupX + 38 + etiketGenisligi + 6, navPanel);
            btnSonraki.Click += (s, e) => HaftaDegistir(1);

            IlerlemeGoster(navPanel, biten, toplam);

            // "This Week" yalnızca başka bir haftaya bakılırken anlamlı.
            if (haftaBaslangic == HaftaBasi(DateTime.Today)) return;

            Button btnBuHafta = new Button();
            btnBuHafta.Text = "This Week";
            btnBuHafta.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnBuHafta.Size = new Size(100, 30);
            btnBuHafta.Location = new Point(grupX + grupGenisligi + 14, 3);
            btnBuHafta.FlatStyle = FlatStyle.Flat;
            btnBuHafta.FlatAppearance.BorderSize = 0;
            btnBuHafta.BackColor = Theme.Accent;
            btnBuHafta.ForeColor = Color.White;
            btnBuHafta.Cursor = Cursors.Hand;
            btnBuHafta.Click += (s, e) =>
            {
                gosterilenHaftaBasi = HaftaBasi(DateTime.Today);
                BuildWeekView();
            };
            navPanel.Controls.Add(btnBuHafta);
        }

        // Haftanın sağ ucundaki ilerleme çubuğu. TaskCompletions gün gün
        // tamamlanmayı zaten tutuyordu ama hiçbir yerde gösterilmiyordu.
        private void IlerlemeGoster(Panel navPanel, int biten, int toplam)
        {
            // Görev yoksa gösterilecek bir ilerleme de yok.
            if (toplam == 0) return;

            int genislik = 160;
            int x = navPanel.Width - genislik;

            Label lblSayi = new Label();
            lblSayi.Text = biten + " of " + toplam + " done";
            lblSayi.Font = new Font("Segoe UI", 8);
            lblSayi.ForeColor = Theme.SubText;
            lblSayi.Size = new Size(genislik, 14);
            lblSayi.Location = new Point(x, 3);
            lblSayi.TextAlign = ContentAlignment.MiddleRight;
            navPanel.Controls.Add(lblSayi);

            Panel yuva = new Panel();
            yuva.Size = new Size(genislik, 6);
            yuva.Location = new Point(x, 21);
            yuva.BackColor = Theme.Card;
            navPanel.Controls.Add(yuva);

            // Bir görev bile bitmişse çubuk görünsün diye en az 2 piksel.
            int dolu = biten == 0
                ? 0
                : Math.Max(2, genislik * biten / toplam);

            if (dolu > 0)
            {
                Panel doluParca = new Panel();
                doluParca.Size = new Size(dolu, 6);
                doluParca.Location = new Point(0, 0);
                doluParca.BackColor = biten == toplam
                    ? Theme.Accent
                    : Theme.TaskAccent;
                yuva.Controls.Add(doluParca);
            }
        }

        private Button HaftaOkButonu(string yazi, int x, Panel sahip)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btn.Size = new Size(32, 30);
            btn.Location = new Point(x, 3);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Theme.Card;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            sahip.Controls.Add(btn);
            return btn;
        }

        // Verilen günün içinde bulunduğu haftanın pazartesisi.
        private static DateTime HaftaBasi(DateTime gun)
        {
            int fark = (int)gun.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            return gun.Date.AddDays(-fark);
        }

        private void HaftaDegistir(int fark)
        {
            gosterilenHaftaBasi = gosterilenHaftaBasi.AddDays(fark * 7);
            BuildWeekView();
        }

        // gun: kartın gösterildiği gün. Tekrarlayan görevlerde tamamlanma
        // kaydı göreve değil, göreve + güne bağlı olduğu için gerekli.
        private Panel CreateDayTaskCard(yappItem gorev, DateTime gun, int genislik)
        {
            Color cardBg = gorev.IsCompleted
                ? Theme.DoneCard
                : Color.White;
            Color textColor = gorev.IsCompleted
                ? Theme.TaskSubText
                : Theme.Text;
            Color accentColor = gorev.IsCompleted
                ? Theme.DoneAccent
                : Theme.TaskAccent;

            Panel kart = new Panel();
            kart.Size = new Size(genislik, 75);
            kart.BackColor = cardBg;
            kart.Margin = new Padding(4);

            // Kart gölge efekti
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol renkli şerit
            Panel solSerit = new Panel();
            solSerit.Size = new Size(4, 75);
            solSerit.Location = new Point(0, 0);
            solSerit.BackColor = gorev.IsCompleted
                ? Theme.DoneAccent
                : Theme.TaskAccent;
            kart.Controls.Add(solSerit);

            // Görev başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = new Font("Calibri", 10,
                gorev.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular);
            lblBaslik.ForeColor = textColor;
            lblBaslik.Location = new Point(12, 8);
            lblBaslik.Size = new Size(genislik - 20, 20);
            kart.Controls.Add(lblBaslik);

            // Açıklama
            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblDesc = new Label();
                lblDesc.Text = gorev.Description;
                lblDesc.Font = new Font("Calibri", 9);
                lblDesc.ForeColor = Theme.TaskSubText;
                lblDesc.Location = new Point(12, 28);
                lblDesc.Size = new Size(genislik - 20, 16);
                kart.Controls.Add(lblDesc);
            }

            // Üç düğme kartın sağ kenarına yaslanır: kolon genişliği
            // değiştiğinde dışarı taşmasınlar.
            int dugmeY = 50;
            int dugmeSag = genislik - 27;

            // Düzenle butonu
            Button btnDuzenle = new Button();
            btnDuzenle.Text = "✎";
            btnDuzenle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnDuzenle.Size = new Size(25, 20);
            btnDuzenle.Location = new Point(dugmeSag - 54, dugmeY);
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.BackColor = Theme.Accent;
            btnDuzenle.ForeColor = Color.White;
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Click += (s, e) =>
            {
                using (AddTaskForm form = new AddTaskForm(gorev))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        BuildWeekView();
                }
            };
            kart.Controls.Add(btnDuzenle);

            // Tamamla butonu
            Button btnToggle = new Button();
            btnToggle.Text = gorev.IsCompleted ? "↩" : "✔";
            btnToggle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnToggle.Size = new Size(25, 20);
            btnToggle.Location = new Point(dugmeSag - 27, dugmeY);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.BackColor = gorev.IsCompleted
                ? Theme.Danger
                : Theme.TaskAccent;
            btnToggle.ForeColor = Color.White;
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Click += (s, e) =>
            {
                bool tamam = DatabaseUi.Try(this, "The task could not be updated.",
                    () =>
                    {
                        if (gorev.IsCompleted)
                            TaskService.UncompleteTask(gorev.Id, gun);
                        else
                            TaskService.CompleteTask(gorev.Id, gun);
                    });

                if (tamam) BuildWeekView();
            };
            kart.Controls.Add(btnToggle);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = new Font("Segoe UI", 9);
            btnSil.Size = new Size(25, 20);
            btnSil.Location = new Point(dugmeSag, dugmeY);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Theme.Danger;
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    gorev.IsRecurring
                        ? "Delete this repeating task?"
                          + "\n\nIt will be removed from every day "
                          + "it repeats on."
                        : "Delete this task?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes
                    && DatabaseUi.Try(this, "The task could not be deleted.",
                        () => TaskService.DeleteTask(gorev.Id)))
                {
                    BuildWeekView();
                }
            };
            kart.Controls.Add(btnSil);

            return kart;
        }



        private void ApplyTheme()
        {
            this.BackColor = Theme.Background;
            headerPanel.BackColor = Theme.Header;
            contentPanel.BackColor = Theme.Background;
        }

        // ── EVENT HANDLER'LAR ─────────────────────────────────────
        private void BtnMonth_Click(object sender, EventArgs e)
        {
            using (MonthlyView form = new MonthlyView())
            {
                form.ShowDialog();
            }
        }

        private void BtnProfil_Click(object sender, EventArgs e)
        {
            using (ProfileForm form = new ProfileForm())
            {
                form.ShowDialog();
                HosgeldinGuncelle();
            }
        }

        private void HosgeldinGuncelle()
        {
            // Profil okunamazsa selamlama isimsiz kalır, pencere yine açılır.
            string[] profil = null;
            DatabaseUi.Try(this, "Your profile could not be loaded.",
                () => profil = LibraryService.GetProfile());

            string isim = profil == null ? "" : profil[0].Trim();

            if (string.IsNullOrEmpty(isim))
                lblHosgeldin.Text = "Good day!";
            else
                lblHosgeldin.Text = "Good day, " + isim + "!";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Takvim bakılan haftadan bir gün açsın; başka bir haftadayken
            // görev eklemek için önce o haftaya dönmek gerekmesin.
            DateTime acilisGunu = gosterilenHaftaBasi == HaftaBasi(DateTime.Today)
                ? DateTime.Today
                : gosterilenHaftaBasi;

            using (AddTaskForm form = new AddTaskForm(acilisGunu))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    BuildWeekView();
                }
            }
        }
    }
}

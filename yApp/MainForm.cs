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
        private Button btnMonth;
        private Button btnAdd;
        private Timer saatTimer;
        private Label lblHosgeldin;

        // Haftalık görünümde gösterilen haftanın pazartesisi.
        private DateTime gosterilenHaftaBasi = HaftaBasi(DateTime.Today);

        // Gece yarısını saatin tıkırtısından yakalamak için.
        private DateTime sonGorulenGun = DateTime.Today;

        // Gezinme çubuğu ve gövde bir kez kuruluyor; arama kutusu her
        // çizimde yeniden yaratılsaydı yazarken odak kaybolurdu.
        private Panel navPanel;
        private Panel bodyPanel;
        private TextBox txtArama;
        private string aramaMetni = "";

        // Çubuğun her çizimde yenilenen parçaları.
        private readonly List<Control> navGecici = new List<Control>();

        // Kesilen başlıkların tamamını gösteren ipucu. Tek örnek:
        // ToolTip bir bileşen, her etiket için yenisini kurmak gereksiz.
        private readonly ToolTip ipucu = new ToolTip();

        // Karşılamanın kırpılmamış hali; kullanılabilir genişlik
        // değiştiğinde yeniden sığdırmak için saklanıyor.
        private string karsilamaTamMetni = "Good day!";

        public MainForm()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();
            GorunumuCiz();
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
                ipucu.Dispose();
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

            GorunumuCiz();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "yApp";
            FormOlcusu.Uygula(this, 1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.Background;

            // ── HEADER CONTAINER (şeffaf, boydan boya) ──
            headerContainer = new Panel();
            headerContainer.Dock = DockStyle.Top;
            headerContainer.Height = Olcek.P(80);
            headerContainer.BackColor = Theme.Background;

            // ── HEADER ŞERİDİ (daraltılmış, sağa dayalı) ──
            headerPanel = new Panel();
            headerPanel.Size = Olcek.P(new Size(800, 80));
            headerPanel.Location = Olcek.P(new Point(455, 5));
            headerPanel.BackColor = Theme.Header;
            headerContainer.Controls.Add(headerPanel);

            // ── LOGO (header dışında sol üstte) ──────────
            try
            {
                PictureBox pbLogo = new PictureBox();
                pbLogo.Size = Olcek.P(new Size(120, 90));
                pbLogo.Location = Olcek.P(new Point(2, 0));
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
            contentPanel.Padding = new Padding(Olcek.P(10));

            this.Controls.Add(contentPanel);
            this.Controls.Add(headerContainer);

            this.ResumeLayout();
            BuildHeader();
            BuildContentCerceve();
        }

        // İçerik alanının kalıcı iskeleti: üstte gezinme çubuğu, altta
        // her çizimde yenilenen gövde.
        private void BuildContentCerceve()
        {
            navPanel = new Panel();
            navPanel.Location = Olcek.P(new Point(10, 8));
            navPanel.Size = new Size(contentPanel.Width - Olcek.P(30), Olcek.P(36));
            navPanel.BackColor = Theme.Background;
            navPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left
                | AnchorStyles.Right;
            contentPanel.Controls.Add(navPanel);

            Label lblAra = new Label();
            lblAra.Text = "FIND";
            lblAra.Font = Yazi.Etiket;
            lblAra.ForeColor = Theme.SubText;
            lblAra.Location = Olcek.P(new Point(0, 12));
            lblAra.AutoSize = true;
            navPanel.Controls.Add(lblAra);

            txtArama = new TextBox();
            txtArama.Font = Yazi.Govde;
            txtArama.Location = Olcek.P(new Point(34, 6));
            txtArama.Size = Olcek.P(new Size(170, 22));
            txtArama.BorderStyle = BorderStyle.None;
            txtArama.BackColor = Theme.Background;
            txtArama.ForeColor = Theme.Text;
            txtArama.TextChanged += (s, e) =>
            {
                aramaMetni = txtArama.Text;
                GorunumuCiz();
            };
            txtArama.KeyDown += (s, e) =>
            {
                // Esc aramayı kapatıp haftaya döndürür.
                if (e.KeyCode != Keys.Escape) return;
                txtArama.Clear();
                e.SuppressKeyPress = true;
            };
            navPanel.Controls.Add(txtArama);

            Panel aramaCizgi = new Panel();
            aramaCizgi.Location = Olcek.P(new Point(34, 28));
            aramaCizgi.Size = Olcek.P(new Size(170, 1));
            aramaCizgi.BackColor = Theme.Accent;
            navPanel.Controls.Add(aramaCizgi);

            bodyPanel = new Panel();
            bodyPanel.Location = Olcek.P(new Point(0, 52));
            bodyPanel.Size = new Size(contentPanel.Width,
                contentPanel.Height - Olcek.P(52));
            bodyPanel.BackColor = Theme.Background;
            bodyPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left
                | AnchorStyles.Right | AnchorStyles.Bottom;
            contentPanel.Controls.Add(bodyPanel);

            // Kolonlar ve sonuç satırları genişlikten hesaplanıyor;
            // boyutlandırma bitince yeniden çizilmeleri gerekiyor.
            this.ResizeEnd += (s, e) => GorunumuCiz();
        }

        // Çubuğun geçici parçalarını kaldırır; arama kutusu kalır.
        private void NavGeciciTemizle()
        {
            foreach (Control ctrl in navGecici)
            {
                navPanel.Controls.Remove(ctrl);
                ctrl.Dispose();
            }
            navGecici.Clear();
        }

        // Gövdenin içeriği her çizimde baştan kuruluyor; eskisi atılmalı
        // ve ipucu kayıtları bırakılmalı. Gerekçesi Helpers/Kirpma'da —
        // eksik bırakılması pencere tanıtıcılarını tükettiği için çökmeye
        // yol açıyordu.
        private void GovdeTemizle()
        {
            Kirpma.Temizle(ipucu, bodyPanel);
        }

        private void NavEkle(Control ctrl)
        {
            navPanel.Controls.Add(ctrl);
            navGecici.Add(ctrl);
        }

        // Arama kutusu doluysa sonuçlar, boşsa hafta çizilir.
        private void GorunumuCiz()
        {
            NavGeciciTemizle();
            GovdeTemizle();

            CultureInfo enUs = Kultur.Arayuz;

            if (string.IsNullOrWhiteSpace(aramaMetni))
                BuildWeekView(enUs);
            else
                BuildAramaSonuclari(enUs);
        }

        private void BuildHeader()
        {
            // ── SAAT ─────────────────────────────────
            lblSaat = new Label();
            lblSaat.Text = DateTime.Now.ToString("HH:mm:ss");
            lblSaat.Font = Yazi.Saat;
            lblSaat.ForeColor = Color.White;
            lblSaat.AutoSize = true;
            //lblSaat.Location = Olcek.P(new Point(15, 18));
            headerPanel.Controls.Add(lblSaat);

            // ── AY BUTONU ────────────────────────────
            btnMonth = new Button();
            btnMonth.Name = "btnMonth";
            btnMonth.Text = DateTime.Now.ToString("MMMM yyyy",
                Kultur.Arayuz).ToUpper();
            btnMonth.Font = Yazi.GovdeKalin;
            btnMonth.Size = Olcek.P(new Size(150, 36));
            btnMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMonth.FlatStyle = FlatStyle.Flat;
            btnMonth.FlatAppearance.BorderSize = 1;
            btnMonth.FlatAppearance.BorderColor = Color.White;
            btnMonth.BackColor = Theme.Accent;
            btnMonth.ForeColor = Color.White;
            btnMonth.Cursor = Cursors.Hand;
            btnMonth.Click += BtnMonth_Click;
            headerPanel.Controls.Add(btnMonth);

            // ── YENİ GÖREV BUTONU ────────────────────
            btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Task";
            btnAdd.Font = Yazi.GovdeKalin;
            btnAdd.Size = Olcek.P(new Size(120, 36));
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
            btnProfil.Font = Yazi.ProfilSimge;
            btnProfil.Size = Olcek.P(new Size(45, 45));
            // Sol taraftaki bir düğme; sağa yaslı olsaydı pencere
            // daraldığında sola kayıp ekran dışında kalırdı.
            btnProfil.Anchor = AnchorStyles.Top | AnchorStyles.Left;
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
            lblHosgeldin.Font = Yazi.Selamlama;
            lblHosgeldin.ForeColor = Color.White;
            lblHosgeldin.AutoSize = true;
            lblHosgeldin.Location = Olcek.P(new Point(10, 20));  
            headerPanel.Controls.Add(lblHosgeldin);  

            btnProfil.Location = Olcek.P(new Point(140, 24));

            this.Shown += (s, e) =>
            {
                HeaderYerlestir();
                HosgeldinGuncelle();
            };

            // Pencere yeniden boyutlandırılabildiğinde şerit de takip etsin.
            this.Resize += (s, e) => HeaderYerlestir();
        }      

        // Başlık şeridi sağa yaslı durur. Konumu sabit x=455 idi: pencere
        // daraldığında şerit sağdan kesiliyor, "+ Add Task" ekran dışında
        // kalıyordu. Artık sola doğru uzuyor, logonun ve profil düğmesinin
        // durduğu ilk 190 pikselin soluna geçmiyor.
        private void HeaderYerlestir()
        {
            if (headerPanel == null || btnAdd == null) return;

            int sagBosluk = Olcek.P(29);
            int enSol = Olcek.P(190);
            int istenen = Olcek.P(800);

            int sag = headerContainer.Width - sagBosluk;
            int sol = Math.Max(enSol, sag - istenen);
            int genislik = Math.Max(Olcek.P(120), sag - sol);

            headerPanel.Location = new Point(sol, Olcek.P(5));
            headerPanel.Size = new Size(genislik, Olcek.P(80));

            // Sağdan sola 12/16 piksellik boşluklarla.
            btnAdd.Location = new Point(genislik - Olcek.P(150), Olcek.P(15));
            btnMonth.Location = new Point(genislik - Olcek.P(312), Olcek.P(15));
            lblSaat.Location = new Point(genislik - Olcek.P(425), Olcek.P(18));

            // Kullanılabilir genişlik değişti; karşılama yeniden sığsın.
            KarsilamayiSigdir();
        }

        private void BuildWeekView(CultureInfo enUs)
        {
            DateTime bugun = DateTime.Today;
            DateTime haftaBaslangic = gosterilenHaftaBasi;

            string[] gunIsimleri = { "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday", "Sunday" };

            int kolonGenisligi = (bodyPanel.Width - Olcek.P(30)) / 7;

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
                gunPanel.Location = new Point(i * kolonGenisligi + Olcek.P(10), 0);
                gunPanel.Size = new Size(kolonGenisligi - Olcek.P(5),
                    bodyPanel.Height - Olcek.P(20));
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

                bodyPanel.Controls.Add(gunPanel);

                // ── GÜN BAŞLIĞI ─────────────────────────
                Panel baslikPanel = new Panel();
                baslikPanel.Dock = DockStyle.Top;
                baslikPanel.Height = Olcek.P(60);
                baslikPanel.BackColor = bugunMu
                    ? Theme.Accent //clrYesil 
                    : Theme.DayHeader;
                gunPanel.Controls.Add(baslikPanel);

                // Gün adı
                Label lblGunAdi = new Label();
                lblGunAdi.Text = gunIsimleri[i];
                lblGunAdi.Font = Yazi.GovdeKalin;
                lblGunAdi.ForeColor = bugunMu
                    ? Color.White
                    : Theme.TaskSubText;
                lblGunAdi.Location = Olcek.P(new Point(8, 8));
                lblGunAdi.AutoSize = true;
                baslikPanel.Controls.Add(lblGunAdi);

                // Tarih
                Label lblTarih = new Label();
                lblTarih.Text = gun.ToString("dd MMM", enUs);
                lblTarih.Font = Yazi.Tarih;
                lblTarih.ForeColor = bugunMu
                    ? Color.White
                    : Theme.DayHeaderText;
                lblTarih.Location = Olcek.P(new Point(8, 26));
                lblTarih.AutoSize = true;
                baslikPanel.Controls.Add(lblTarih);

                // Bugün rozeti
                if (bugunMu)
                {
                    Label lblBugun = new Label();
                    lblBugun.Text = "TODAY";
                    lblBugun.Font = Yazi.Etiket;
                    lblBugun.ForeColor = Color.White;
                    lblBugun.BackColor = Theme.TodayBadge;
                    lblBugun.AutoSize = true;
                    lblBugun.Location = new Point(kolonGenisligi - Olcek.P(70), Olcek.P(8));
                    lblBugun.Padding = new Padding(
                        Olcek.P(4), Olcek.P(2), Olcek.P(4), Olcek.P(2));
                    baslikPanel.Controls.Add(lblBugun);
                }

                // Günün sayacı. Görev yoksa yazılmıyor: boş kolonda "0/0"
                // gürültüden başka bir şey değil.
                if (gunToplam > 0)
                {
                    Label lblSayac = new Label();
                    lblSayac.Text = gunBiten + "/" + gunToplam;
                    lblSayac.Font = Yazi.Etiket;
                    lblSayac.ForeColor = bugunMu
                        ? Color.White
                        : Theme.DayHeaderText;
                    lblSayac.Size = Olcek.P(new Size(60, 16));
                    lblSayac.Location = new Point(gunPanel.Width - Olcek.P(66), Olcek.P(36));
                    lblSayac.TextAlign = ContentAlignment.MiddleRight;
                    baslikPanel.Controls.Add(lblSayac);
                }

                // ── GÖREVLER PANELİ ──────────────────────
                Panel gorevlerPanel = new Panel();
                gorevlerPanel.Location = Olcek.P(new Point(0, 65));
                gorevlerPanel.Size = new Size(gunPanel.Width, gunPanel.Height - Olcek.P(65));
                gorevlerPanel.AutoScroll = true;
                gorevlerPanel.BackColor = Color.Transparent;
                gunPanel.Controls.Add(gorevlerPanel);

                // Görevleri yükle
                List<yappItem> gorevler = gunlukGorevler[i];
                int gorevY = Olcek.P(8);

                foreach (yappItem gorev in gorevler)
                {
                    Panel gorevKart = CreateDayTaskCard(gorev, gun, kolonGenisligi - 20);
                    gorevKart.Location = new Point(Olcek.P(5), gorevY);
                    gorevlerPanel.Controls.Add(gorevKart);
                    gorevY += gorevKart.Height + Olcek.P(8);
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
            // Metin en uzun halinde 215px ("29 Dec - 04 Jan 2027",
            // Georgia 13 Bold); kutu 210px'ti ve her hafta satir atliyordu.
            int etiketGenisligi = Olcek.P(250);
            int grupGenisligi = Olcek.P(32 + 6) + etiketGenisligi
                + Olcek.P(6 + 32);
            int grupX = (navPanel.Width - grupGenisligi) / 2;

            Button btnOnceki = HaftaOkButonu("‹", grupX);
            btnOnceki.Click += (s, e) => HaftaDegistir(-1);

            Label lblHafta = new Label();
            lblHafta.Name = "lblHafta";
            lblHafta.Text = haftaBaslangic.ToString("dd MMM", kultur) + "  –  "
                + haftaBaslangic.AddDays(6).ToString("dd MMM yyyy", kultur);
            lblHafta.Font = Yazi.Tarih;
            lblHafta.ForeColor = Theme.Text;
            lblHafta.Size = new Size(etiketGenisligi, Olcek.P(30));
            lblHafta.Location = new Point(grupX + Olcek.P(38), Olcek.P(3));
            lblHafta.TextAlign = ContentAlignment.MiddleCenter;
            // Kutu 250px. Bu etiket bir kez zaten kırpılmıştı (metin
            // 215px'ti, kutu 210px) ve Windows ölçeği %150 olsa metin
            // 321px'e çıkıp 71px taşıyor. Taşarsa "…" göstersin.
            Kirpma.Isaretle(ipucu, lblHafta, lblHafta.Text);
            NavEkle(lblHafta);

            Button btnSonraki = HaftaOkButonu("›",
                grupX + 38 + etiketGenisligi + 6);
            btnSonraki.Click += (s, e) => HaftaDegistir(1);

            IlerlemeGoster(biten, toplam);

            // "This Week" yalnızca başka bir haftaya bakılırken anlamlı.
            if (haftaBaslangic == HaftaBasi(DateTime.Today)) return;

            Button btnBuHafta = new Button();
            btnBuHafta.Text = "This Week";
            btnBuHafta.Font = Yazi.KucukKalin;
            btnBuHafta.Size = Olcek.P(new Size(100, 30));
            btnBuHafta.Location = new Point(grupX + grupGenisligi + Olcek.P(14), Olcek.P(3));
            btnBuHafta.FlatStyle = FlatStyle.Flat;
            btnBuHafta.FlatAppearance.BorderSize = 0;
            btnBuHafta.BackColor = Theme.Accent;
            btnBuHafta.ForeColor = Color.White;
            btnBuHafta.Cursor = Cursors.Hand;
            btnBuHafta.Click += (s, e) =>
            {
                gosterilenHaftaBasi = HaftaBasi(DateTime.Today);
                GorunumuCiz();
            };
            NavEkle(btnBuHafta);
        }

        // Haftanın sağ ucundaki ilerleme çubuğu. TaskCompletions gün gün
        // tamamlanmayı zaten tutuyordu ama hiçbir yerde gösterilmiyordu.
        private void IlerlemeGoster(int biten, int toplam)
        {
            // Görev yoksa gösterilecek bir ilerleme de yok.
            if (toplam == 0) return;

            int genislik = Olcek.P(160);
            int x = navPanel.Width - genislik;

            Label lblSayi = new Label();
            lblSayi.Text = biten + " of " + toplam + " done";
            lblSayi.Font = Yazi.Mikro;
            lblSayi.ForeColor = Theme.SubText;
            lblSayi.Size = new Size(genislik, Olcek.P(14));
            lblSayi.Location = new Point(x, Olcek.P(3));
            lblSayi.TextAlign = ContentAlignment.MiddleRight;
            // Pencere daralınca sağ kenarı takip etsin.
            lblSayi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            NavEkle(lblSayi);

            Panel yuva = new Panel();
            yuva.Size = new Size(genislik, Olcek.P(6));
            yuva.Location = new Point(x, Olcek.P(21));
            yuva.BackColor = Theme.Card;
            yuva.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            NavEkle(yuva);

            // Bir görev bile bitmişse çubuk görünsün diye en az 2 piksel.
            int dolu = biten == 0
                ? 0
                : Math.Max(Olcek.P(2), genislik * biten / toplam);

            if (dolu > 0)
            {
                Panel doluParca = new Panel();
                doluParca.Size = new Size(dolu, Olcek.P(6));
                doluParca.Location = Olcek.P(new Point(0, 0));
                doluParca.BackColor = biten == toplam
                    ? Theme.Accent
                    : Theme.TaskAccent;
                yuva.Controls.Add(doluParca);
            }
        }

        private Button HaftaOkButonu(string yazi, int x)
        {
            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = Yazi.Simge;
            btn.Size = Olcek.P(new Size(32, 30));
            btn.Location = new Point(x, Olcek.P(3));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Theme.Card;
            btn.ForeColor = Theme.Accent;
            btn.Cursor = Cursors.Hand;
            NavEkle(btn);
            return btn;
        }

        // ── ARAMA SONUÇLARI ──────────────────────────────────────

        private void BuildAramaSonuclari(CultureInfo kultur)
        {
            string terim = aramaMetni.Trim();

            List<yappItem> sonuclar = null;
            bool okundu = DatabaseUi.Try(this, "The search could not be run.",
                () => sonuclar = TaskService.SearchTasks(terim));

            if (!okundu) sonuclar = new List<yappItem>();

            Label lblOzet = new Label();
            lblOzet.Text = sonuclar.Count == 0
                ? "Nothing matches \"" + terim + "\""
                : sonuclar.Count
                  + (sonuclar.Count == 1 ? " match for \"" : " matches for \"")
                  + terim + "\"";
            lblOzet.Font = Yazi.TarihOrta;
            lblOzet.ForeColor = Theme.Text;
            lblOzet.Location = Olcek.P(new Point(12, 4));
            lblOzet.AutoSize = true;
            bodyPanel.Controls.Add(lblOzet);

            Panel liste = new Panel();
            liste.Location = Olcek.P(new Point(10, 36));
            liste.Size = new Size(bodyPanel.Width - Olcek.P(20), bodyPanel.Height - Olcek.P(56));
            liste.AutoScroll = true;
            liste.BackColor = Theme.Background;
            bodyPanel.Controls.Add(liste);

            int y = 0;
            foreach (yappItem gorev in sonuclar)
            {
                Panel satir = AramaSatiri(gorev, kultur, liste.Width - 30);
                satir.Location = new Point(0, y);
                liste.Controls.Add(satir);
                y += satir.Height + Olcek.P(6);
            }
        }

        private Panel AramaSatiri(yappItem gorev, CultureInfo kultur, int genislik)
        {
            Panel kart = new Panel();
            kart.Size = new Size(genislik, Olcek.P(56));
            kart.BackColor = Color.White;

            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            Panel serit = new Panel();
            serit.Size = Olcek.P(new Size(4, 56));
            serit.Location = Olcek.P(new Point(0, 0));
            serit.BackColor = gorev.IsRecurring
                ? Theme.Accent
                : Theme.TaskAccent;
            kart.Controls.Add(serit);

            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = Yazi.GovdeKalin;
            lblBaslik.ForeColor = Theme.Text;
            lblBaslik.Location = Olcek.P(new Point(14, 8));
            lblBaslik.Size = new Size(genislik - Olcek.P(380), Olcek.P(20));
            Kirpma.Isaretle(ipucu, lblBaslik, gorev.Title);
            kart.Controls.Add(lblBaslik);

            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblAciklama = new Label();
                lblAciklama.Text = gorev.Description;
                lblAciklama.Font = Yazi.Kucuk;
                lblAciklama.ForeColor = Theme.TaskSubText;
                lblAciklama.Location = Olcek.P(new Point(14, 30));
                lblAciklama.Size = new Size(genislik - Olcek.P(380), Olcek.P(18));
                kart.Controls.Add(lblAciklama);
            }

            Label lblNe = new Label();
            lblNe.Text = NeZaman(gorev, kultur);
            lblNe.Font = Yazi.Kucuk;
            lblNe.ForeColor = Theme.SubText;
            lblNe.Size = Olcek.P(new Size(260, 20));
            lblNe.Location = new Point(genislik - Olcek.P(365), Olcek.P(18));
            lblNe.TextAlign = ContentAlignment.MiddleRight;
            kart.Controls.Add(lblNe);

            Button btnGit = new Button();
            btnGit.Text = "Go to week";
            btnGit.Font = Yazi.Etiket;
            btnGit.Size = Olcek.P(new Size(80, 26));
            btnGit.Location = new Point(genislik - Olcek.P(95), Olcek.P(15));
            btnGit.FlatStyle = FlatStyle.Flat;
            btnGit.FlatAppearance.BorderSize = 0;
            btnGit.BackColor = Theme.Accent;
            btnGit.ForeColor = Color.White;
            btnGit.Cursor = Cursors.Hand;
            btnGit.Click += (s, e) =>
            {
                gosterilenHaftaBasi = HaftaBasi(GorevGunu(gorev));

                // Kutuyu temizlemek görünümü yeniden çizip bu düğmeyi de
                // yok ediyor; olaydan çıkıldıktan sonra yapılsın.
                BeginInvoke(new Action(() => txtArama.Clear()));
            };
            kart.Controls.Add(btnGit);

            return kart;
        }

        // Görevin takvimdeki yeri: tekrarlamayanda planlandığı gün,
        // tekrarlayanda başladığı gün.
        private static DateTime GorevGunu(yappItem gorev)
        {
            if (!gorev.IsRecurring && gorev.DueDate.HasValue)
                return gorev.DueDate.Value;

            if (gorev.StartDate.HasValue)
                return gorev.StartDate.Value;

            return DateTime.Today;
        }

        private static string NeZaman(yappItem gorev, CultureInfo kultur)
        {
            if (!gorev.IsRecurring)
            {
                return gorev.DueDate.HasValue
                    ? gorev.DueDate.Value.ToString("ddd dd MMM yyyy", kultur)
                    : "No date";
            }

            string gunler = KisaGunler(gorev.RecurringPattern);
            string metin = "Every " + (gunler.Length == 0 ? "week" : gunler);

            if (gorev.EndDate.HasValue)
                metin += " until "
                    + gorev.EndDate.Value.ToString("dd MMM yyyy", kultur);

            return metin;
        }

        // Yedi gün seçiliyse tam adlar satıra sığmıyor.
        private static string KisaGunler(string desen)
        {
            if (string.IsNullOrEmpty(desen)) return "";

            string[] parcalar = desen.Split(',');
            for (int i = 0; i < parcalar.Length; i++)
            {
                string gun = parcalar[i].Trim();
                parcalar[i] = gun.Length > 3 ? gun.Substring(0, 3) : gun;
            }

            return string.Join(", ", parcalar);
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
            GorunumuCiz();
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
            kart.Size = new Size(genislik, Olcek.P(80));
            kart.BackColor = cardBg;
            kart.Margin = new Padding(Olcek.P(4));

            // Kart gölge efekti
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol renkli şerit
            Panel solSerit = new Panel();
            solSerit.Size = Olcek.P(new Size(4, 80));
            solSerit.Location = Olcek.P(new Point(0, 0));
            solSerit.BackColor = gorev.IsCompleted
                ? Theme.DoneAccent
                : Theme.TaskAccent;
            kart.Controls.Add(solSerit);

            // Görev başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = gorev.IsCompleted ? Yazi.GovdeCizili : Yazi.Govde;
            lblBaslik.ForeColor = textColor;
            lblBaslik.Location = Olcek.P(new Point(14, 8));
            lblBaslik.Size = new Size(genislik - Olcek.P(24), Olcek.P(20));
            Kirpma.Isaretle(ipucu, lblBaslik, gorev.Title);
            kart.Controls.Add(lblBaslik);

            // Açıklama
            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblDesc = new Label();
                lblDesc.Text = gorev.Description;
                lblDesc.Font = Yazi.Kucuk;
                lblDesc.ForeColor = Theme.TaskSubText;
                lblDesc.Location = Olcek.P(new Point(14, 29));
                lblDesc.Size = new Size(genislik - Olcek.P(24), Olcek.P(16));
                Kirpma.Isaretle(ipucu, lblDesc, gorev.Description);
                kart.Controls.Add(lblDesc);
            }

            // Üç düğme kartın sağ kenarına yaslanır: kolon genişliği
            // değiştiğinde dışarı taşmasınlar. 28x24, aralarında 4px —
            // önceki 25x20 rahat tıklama hedefinin altındaydı.
            int dugmeY = Olcek.P(50);
            int dugmeAdim = Olcek.P(32);
            int dugmeSag = genislik - dugmeAdim;

            // Düzenle butonu
            Button btnDuzenle = new Button();
            btnDuzenle.Text = "✎";
            btnDuzenle.Font = Yazi.KucukKalin;
            btnDuzenle.Size = Olcek.P(new Size(28, 24));
            btnDuzenle.Location = new Point(dugmeSag - dugmeAdim * 2, dugmeY);
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderSize = 0;
            // Üç düğme işlev sırasına göre ayrışır: düzenle sessiz,
            // tamamla birincil, sil kırmızı. Tamamla turuncu olduğunda
            // silme düğmesiyle karışıyordu — ikisi de sıcak renkti ve
            // yan yana duruyorlardı.
            btnDuzenle.BackColor = Theme.Card;
            btnDuzenle.ForeColor = Theme.Text;
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Click += (s, e) =>
            {
                using (AddTaskForm form = new AddTaskForm(gorev))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        GorunumuCiz();
                }
            };
            kart.Controls.Add(btnDuzenle);

            // Tamamla butonu
            Button btnToggle = new Button();
            btnToggle.Text = gorev.IsCompleted ? "↩" : "✔";
            btnToggle.Font = Yazi.KucukKalin;
            btnToggle.Size = Olcek.P(new Size(28, 24));
            btnToggle.Location = new Point(dugmeSag - dugmeAdim, dugmeY);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            // Tamamlanmış görevde bu düğme geri almaya dönüşüyor ve
            // kırmızıydı: silme düğmesinin yanında iki kırmızı düğme
            // oluyordu. Durumu zaten kartın kendisi (soluk zemin, üstü
            // çizili başlık) ve simge (✔ / ↩) anlatıyor.
            btnToggle.BackColor = Theme.Accent;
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

                if (tamam) GorunumuCiz();
            };
            kart.Controls.Add(btnToggle);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = Yazi.Kucuk;
            btnSil.Size = Olcek.P(new Size(28, 24));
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
                    GorunumuCiz();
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

            karsilamaTamMetni = string.IsNullOrEmpty(isim)
                ? "Good day!"
                : "Good day, " + isim + "!";

            KarsilamayiSigdir();
        }

        // Karşılama kullanıcının adını taşıyor ve AutoSize: uzun bir adda
        // büyüyüp saatin üstüne biner. Ölçüldü — "Abdurrahman Muhammeddin"
        // ile sağ kenarı 299px, saat 375px'te başlıyor; yani payı 76px.
        //
        // Hem metin hem de kullanılabilir genişlik değişebildiği için
        // (ad güncellenince, pencere boyutlanınca) iki yerden de buraya
        // geliniyor.
        private void KarsilamayiSigdir()
        {
            if (lblHosgeldin == null || headerPanel == null) return;

            // Saat genislik-425'te başlıyor; etiket x=10'da duruyor.
            // Aralarında 12px nefes bırakılıyor.
            int kullanilabilir = headerPanel.Width - Olcek.P(425 + 10 + 12);

            Kirpma.MetniSigdir(ipucu, lblHosgeldin,
                karsilamaTamMetni, kullanilabilir);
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
                    GorunumuCiz();
                }
            }
        }
    }
}

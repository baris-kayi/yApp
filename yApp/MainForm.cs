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
            // Ana pencereler simge durumuna küçültülebilir. İletişim
            // kutuları (görev/kitap/film ekleme, profil düzenleme)
            // değil: onlar başka bir pencerenin üstünde açılan kısa
            // ömürlü kutular ve Windows'ta da küçültülmezler.
            //
            // FormOlcusu'ndan SONRA yazılıyor: o, pencere ekrana
            // sığmazsa kenarlık biçimini değiştiriyor.
            this.MinimizeBox = true;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.Canvas;

            // ── HEADER CONTAINER (şeffaf, boydan boya) ──
            headerContainer = new Panel();
            headerContainer.Dock = DockStyle.Top;
            headerContainer.Height = Olcek.P(80);
            headerContainer.BackColor = Theme.Canvas;

            // ── HEADER ŞERİDİ (daraltılmış, sağa dayalı) ──
            headerPanel = new Panel();
            headerPanel.Size = Olcek.P(new Size(800, 80));
            headerPanel.Location = Olcek.P(new Point(455, 5));
            headerPanel.BackColor = Theme.HeaderBar;
            headerContainer.Controls.Add(headerPanel);

            // ── LOGO (header dışında sol üstte) ──────────
            try
            {
                PictureBox pbLogo = new PictureBox();
                pbLogo.Size = Olcek.P(new Size(120, 90));
                pbLogo.Location = Olcek.P(new Point(2, 0));
                pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
                pbLogo.BackColor = Color.Transparent;
                pbLogo.Image = GomuluDosyalar.Logo();
                headerContainer.Controls.Add(pbLogo);
            }
            catch { }

            // ── CONTENT ──────────────────────────────────
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;
            contentPanel.BackColor = Theme.Canvas;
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
            navPanel.BackColor = Theme.Canvas;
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
            txtArama.BackColor = Theme.Canvas;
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
            bodyPanel.BackColor = Theme.Canvas;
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
            // İkincil eylem: dolgu şeridin kendisi, tanımı beyaz
            // kenarlık veriyor. Dolgulu olsaydı birincil düğmeyle
            // aynı ağırlıkta görünürdü.
            btnMonth.BackColor = Theme.HeaderBar;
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
            // Başlık şeridinin tek turuncu ögesi: ekrandaki birincil
            // eylem bu. Şerit nötr olduğu için turuncu burada hem
            // görünür hem anlamlı (beyaz yazıyla 5,48:1).
            btnAdd.BackColor = Theme.ButonBirincil;
            btnAdd.ForeColor = Color.White;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.Click += BtnAdd_Click;
            headerPanel.Controls.Add(btnAdd);

            // ── PROFİL BUTONU ────────────────────────
            btnProfil = new Button();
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
            // Fotoğraf varsa düğmenin tamamını daire olarak kaplıyor;
            // yoksa metindeki simge ve kare kenarlık görünür.
            btnProfil.Paint += (s, e) =>
            {
                if (profilResmi == null) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle daire = new Rectangle(0, 0,
                    btnProfil.Width, btnProfil.Height);
                ProfilResmi.DaireCiz(e.Graphics, profilResmi, daire);

                // Kare kenarlığın yerine halka: düğme artık daire,
                // FlatAppearance'ın dörtgeni köşelerde asılı kalırdı.
                int kalinlik = Olcek.P(3);
                using (Pen kalem = new Pen(Theme.Header, kalinlik))
                    e.Graphics.DrawEllipse(kalem,
                        kalinlik / 2f, kalinlik / 2f,
                        btnProfil.Width - kalinlik,
                        btnProfil.Height - kalinlik);
            };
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
                ProfilResminiTazele();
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

        private void ApplyTheme()
        {
            this.BackColor = Theme.Canvas;
            headerPanel.BackColor = Theme.HeaderBar;
            contentPanel.BackColor = Theme.Canvas;
        }

        // ── EVENT HANDLER'LAR ─────────────────────────────────────
        private void BtnMonth_Click(object sender, EventArgs e)
        {
            using (MonthlyView form = new MonthlyView())
            {
                form.ShowDialog();
            }
        }

        // Ana ekranın köşesindeki küçük profil düğmesi ve içinde
        // gösterilen fotoğraf. Profil penceresi kapanınca tazeleniyor.
        private Button btnProfil;
        private Image profilResmi;

        private void ProfilResminiTazele()
        {
            byte[] ham = null;
            DatabaseUi.Try(this, "Your profile photo could not be loaded.",
                () => ham = LibraryService.GetProfilePhoto());

            if (profilResmi != null)
            {
                profilResmi.Dispose();
                profilResmi = null;
            }
            profilResmi = ProfilResmi.Yukle(ham);

            if (btnProfil == null) return;

            // Fotoğraf varken simge altında kalır ve kenarlarından
            // sızar; metin kaldırılıyor, fotoğraf gidince geri geliyor.
            btnProfil.Text = profilResmi == null ? "👤" : "";

            // Fotoğraf varken düğme daire; köşeler kesiliyor ve
            // kare kenarlık kapatılıyor. Fotoğraf kaldırılırsa
            // eski haline dönüyor.
            Region eski = btnProfil.Region;
            if (profilResmi == null)
            {
                btnProfil.Region = null;
                btnProfil.FlatAppearance.BorderSize = 3;
            }
            else
            {
                using (GraphicsPath yol = new GraphicsPath())
                {
                    yol.AddEllipse(0, 0,
                        btnProfil.Width, btnProfil.Height);
                    btnProfil.Region = new Region(yol);
                }
                btnProfil.FlatAppearance.BorderSize = 0;
            }
            if (eski != null) eski.Dispose();

            btnProfil.Invalidate();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (profilResmi != null)
            {
                profilResmi.Dispose();
                profilResmi = null;
            }
        }

        private void BtnProfil_Click(object sender, EventArgs e)
        {
            using (ProfileForm form = new ProfileForm())
            {
                form.ShowDialog();
                HosgeldinGuncelle();
                ProfilResminiTazele();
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

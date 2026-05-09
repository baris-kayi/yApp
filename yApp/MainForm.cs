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
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class MainForm : Form
    {
        // Tema renkleri
        // Ana renkler — istediğin rengi buradan değiştir
        private Color clrBackground = Color.FromArgb(235, 240, 233);  
        private Color clrHeader = Color.FromArgb(211, 120, 80);
        private Color clrAccent = Color.FromArgb(59, 130, 246);
        private Color clrYesil = Color.FromArgb(108, 120, 104);
        private Color clrText = Color.FromArgb(60, 50, 45); //40, 40, 50
        private Color clrSubText = Color.FromArgb(100, 100, 120);
        private Color clrCard = Color.White;
        private Color clrBorder = Color.FromArgb(200, 195, 180);

        private Panel contentPanel;
        private Panel headerPanel;
        private Panel headerContainer; 
        private Label lblSaat;
        private Timer saatTimer;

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
            };
            saatTimer.Start();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "yApp";
            this.Size = new Size(1300, 750);
            this.MinimumSize = new Size(1300, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = clrBackground;

            // ── HEADER CONTAINER (şeffaf, boydan boya) ──
            headerContainer = new Panel();
            headerContainer.Dock = DockStyle.Top;
            headerContainer.Height = 80;
            headerContainer.BackColor = clrBackground;

            // ── HEADER ŞERİDİ (daraltılmış, sağa dayalı) ──
            headerPanel = new Panel();
            headerPanel.Size = new Size(700, 80);
            headerPanel.Location = new Point(550, 5);
            headerPanel.BackColor = clrHeader;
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
            contentPanel.BackColor = clrBackground;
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
            lblSaat.Location = new Point(15, 18);
            headerPanel.Controls.Add(lblSaat);

            // ── AY BUTONU ────────────────────────────
            Button btnMonth = new Button();
            btnMonth.Name = "btnMonth";
            btnMonth.Text = DateTime.Now.ToString("MMMM yyyy",
                new CultureInfo("en-US")).ToUpper();
            btnMonth.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnMonth.Size = new Size(140, 36);
            btnMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMonth.FlatStyle = FlatStyle.Flat;
            btnMonth.FlatAppearance.BorderSize = 2;
            btnMonth.FlatAppearance.BorderColor = Color.White;
            btnMonth.BackColor = Color.FromArgb(252, 125, 2);//Transparent;
            btnMonth.ForeColor = Color.White;
            btnMonth.Cursor = Cursors.Hand;
            btnMonth.Click += BtnMonth_Click;
            headerPanel.Controls.Add(btnMonth);

            // ── YENİ GÖREV BUTONU ────────────────────
            Button btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Add Task";
            btnAdd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnAdd.Size = new Size(120, 36);
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.BackColor = Color.FromArgb(59, 130, 246); //59, 130, 246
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
            btnProfil.FlatAppearance.BorderColor = Color.FromArgb(252, 125, 2); 
            btnProfil.BackColor = Color.Transparent;
            btnProfil.ForeColor = Color.FromArgb(252, 125, 2); 
            btnProfil.Cursor = Cursors.Hand;
            headerContainer.Controls.Add(btnProfil);

            // Butonların konumlarını form göründükten sonra ayarla
            this.Shown += (s, e) =>
            {
                btnProfil.Location = new Point(140, 24); //headerPanel.Width - 55
                btnAdd.Location = new Point(headerPanel.Width - 150, 15);
                btnMonth.Location = new Point(headerPanel.Width - 300, 15);
            };
        }      

        private void BuildWeekView()
        {
            contentPanel.Controls.Clear();

            DateTime bugun = DateTime.Today;
            int fark = (int)bugun.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            DateTime haftaBaslangic = bugun.AddDays(-fark);

            string[] gunIsimleri = { "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday", "Sunday" };

            int kolonGenisligi = (contentPanel.Width - 30) / 7;

            for (int i = 0; i < 7; i++)
            {
                DateTime gun = haftaBaslangic.AddDays(i);
                bool bugunMu = gun.Date == bugun.Date;

                // ── GÜN KOLONU ──────────────────────────
                Panel gunPanel = new Panel();
                gunPanel.Location = new Point(i * kolonGenisligi + 10, 10);
                gunPanel.Size = new Size(kolonGenisligi - 5, contentPanel.Height - 30);
                gunPanel.BackColor = bugunMu
                    ? Color.FromArgb(240, 248, 255)
                    : Color.White;
                gunPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

                // Kolon sağ kenarı ayırıcı çizgi
                gunPanel.Paint += (s, e) =>
                {
                    using (Pen pen = new Pen(clrBorder, 1))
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
                    ? clrYesil
                    : Color.FromArgb(235, 232, 225);
                gunPanel.Controls.Add(baslikPanel);

                // Gün adı
                Label lblGunAdi = new Label();
                lblGunAdi.Text = gunIsimleri[i];
                lblGunAdi.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lblGunAdi.ForeColor = bugunMu
                    ? Color.White
                    : Color.FromArgb(100, 100, 120);
                lblGunAdi.Location = new Point(8, 8);
                lblGunAdi.AutoSize = true;
                baslikPanel.Controls.Add(lblGunAdi);

                // Tarih
                Label lblTarih = new Label();
                lblTarih.Text = gun.ToString("dd MMM",
                    new CultureInfo("tr-TR"));
                lblTarih.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                lblTarih.ForeColor = bugunMu
                    ? Color.White
                    : Color.FromArgb(60, 60, 80);
                lblTarih.Location = new Point(8, 26);
                lblTarih.AutoSize = true;
                baslikPanel.Controls.Add(lblTarih);

                // Bugün rozeti
                if (bugunMu)
                {
                    Label lblBugun = new Label();
                    lblBugun.Text = "BUGÜN";
                    lblBugun.Font = new Font("Segoe UI", 7, FontStyle.Bold);
                    lblBugun.ForeColor = Color.White;
                    lblBugun.BackColor = Color.FromArgb(80, 255, 255, 255);
                    lblBugun.AutoSize = true;
                    lblBugun.Location = new Point(kolonGenisligi - 70, 8);
                    lblBugun.Padding = new Padding(4, 2, 4, 2);
                    baslikPanel.Controls.Add(lblBugun);
                }

                // ── GÖREVLER PANELİ ──────────────────────
                Panel gorevlerPanel = new Panel();
                gorevlerPanel.Location = new Point(0, 65);
                gorevlerPanel.Size = new Size(gunPanel.Width, gunPanel.Height - 65);
                gorevlerPanel.AutoScroll = true;
                gorevlerPanel.BackColor = Color.Transparent;
                gunPanel.Controls.Add(gorevlerPanel);

                // Görevleri yükle
                List<yappItem> gorevler = TaskService.GetTasksByDay(gun);
                int gorevY = 8;

                foreach (yappItem gorev in gorevler)
                {
                    Panel gorevKart = CreateDayTaskCard(gorev, kolonGenisligi - 20);
                    gorevKart.Location = new Point(5, gorevY);
                    gorevlerPanel.Controls.Add(gorevKart);
                    gorevY += gorevKart.Height + 6;
                }
            }
        }

        //private Panel CreateDayTaskCard(yappItem gorev, int genislik)
        //{
        //    // YENİ
        //    Color cardBg = gorev.IsCompleted
        //        ? Color.FromArgb(240, 240, 245)
        //        : Color.White;

        //    Color textColor = gorev.IsCompleted
        //        ? clrSubText
        //        : clrText;

        //    Panel kart = new Panel();
        //    kart.Size = new Size(genislik, 60);
        //    kart.BackColor = cardBg;

        //    // Sol renkli çizgi
        //    Panel solCizgi = new Panel();
        //    solCizgi.Size = new Size(3, 60);
        //    solCizgi.Location = new Point(0, 0);
        //    solCizgi.BackColor = gorev.IsCompleted
        //        ? Color.FromArgb(100, 100, 120)
        //        : clrAccent;
        //    kart.Controls.Add(solCizgi);

        //    // Görev başlığı
        //    Label lblBaslik = new Label();
        //    lblBaslik.Text = gorev.Title;
        //    lblBaslik.Font = new Font("Segoe UI", 8,
        //        gorev.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular);
        //    lblBaslik.ForeColor = textColor;
        //    lblBaslik.Location = new Point(10, 8);
        //    lblBaslik.Size = new Size(genislik - 15, 18);
        //    kart.Controls.Add(lblBaslik);

        //    // Tamamla / Geri Al butonu
        //    Button btnToggle = new Button();
        //    btnToggle.Text = gorev.IsCompleted ? "↩" : "✔";
        //    btnToggle.Font = new Font("Segoe UI", 8);
        //    btnToggle.Size = new Size(28, 22);
        //    btnToggle.Location = new Point(10, 30);
        //    btnToggle.FlatStyle = FlatStyle.Flat;
        //    btnToggle.FlatAppearance.BorderSize = 0;
        //    btnToggle.BackColor = gorev.IsCompleted
        //        ? Color.FromArgb(239, 68, 68)
        //        : clrAccent;
        //    btnToggle.ForeColor = Color.White;
        //    btnToggle.Cursor = Cursors.Hand;
        //    btnToggle.Tag = gorev.Id;
        //    btnToggle.Click += (s, e) =>
        //    {
        //        if (gorev.IsCompleted)
        //            TaskService.UncompleteTask(gorev.Id);
        //        else
        //            TaskService.CompleteTask(gorev.Id);
        //        BuildWeekView();
        //    };
        //    kart.Controls.Add(btnToggle);

        //    // Sil butonu
        //    Button btnSil = new Button();
        //    btnSil.Text = "✕";
        //    btnSil.Font = new Font("Segoe UI", 8);
        //    btnSil.Size = new Size(28, 22);
        //    btnSil.Location = new Point(42, 30);
        //    btnSil.FlatStyle = FlatStyle.Flat;
        //    btnSil.FlatAppearance.BorderSize = 0;
        //    btnSil.BackColor = Color.FromArgb(239, 68, 68);
        //    btnSil.ForeColor = Color.White;
        //    btnSil.Cursor = Cursors.Hand;
        //    btnSil.Tag = gorev.Id;
        //    btnSil.Click += (s, e) =>
        //    {
        //        DialogResult sonuc = MessageBox.Show(
        //            "Bu görevi silmek istediğine emin misin?",
        //            "Görevi Sil",
        //            MessageBoxButtons.YesNo,
        //            MessageBoxIcon.Question);
        //        if (sonuc == DialogResult.Yes)
        //        {
        //            TaskService.DeleteTask(gorev.Id);
        //            BuildWeekView();
        //        }
        //    };
        //    kart.Controls.Add(btnSil);

        //    return kart;
        //}


        private Panel CreateDayTaskCard(yappItem gorev, int genislik)
        {
            Color cardBg = gorev.IsCompleted
                ? Color.FromArgb(245, 245, 248)
                : Color.White;
            Color textColor = gorev.IsCompleted
                ? clrSubText
                : clrText;
            Color accentColor = gorev.IsCompleted
                ? Color.FromArgb(180, 180, 200)
                : clrAccent;

            Panel kart = new Panel();
            kart.Size = new Size(genislik, 75);
            kart.BackColor = cardBg;
            kart.Margin = new Padding(4);

            // Kart gölge efekti
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(clrBorder, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol renkli şerit
            Panel solSerit = new Panel();
            solSerit.Size = new Size(4, 75);
            solSerit.Location = new Point(0, 0);
            solSerit.BackColor = gorev.IsCompleted
                ? Color.FromArgb(180, 180, 200)
                : clrAccent;
            kart.Controls.Add(solSerit);

            // Görev başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = new Font("Segoe UI", 9,
                gorev.IsCompleted ? FontStyle.Strikeout : FontStyle.Bold);
            lblBaslik.ForeColor = textColor;
            lblBaslik.Location = new Point(12, 8);
            lblBaslik.Size = new Size(genislik - 20, 20);
            kart.Controls.Add(lblBaslik);

            // Açıklama
            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblDesc = new Label();
                lblDesc.Text = gorev.Description;
                lblDesc.Font = new Font("Segoe UI", 8);
                lblDesc.ForeColor = clrSubText;
                lblDesc.Location = new Point(12, 28);
                lblDesc.Size = new Size(genislik - 20, 16);
                kart.Controls.Add(lblDesc);
            }

            // Tamamla butonu
            Button btnToggle = new Button();
            btnToggle.Text = gorev.IsCompleted ? "↩" : "✔";
            btnToggle.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            btnToggle.Size = new Size(30, 24);
            btnToggle.Location = new Point(10, 46);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.BackColor = gorev.IsCompleted
                ? Color.FromArgb(239, 68, 68)
                : clrAccent;
            btnToggle.ForeColor = Color.White;
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Click += (s, e) =>
            {
                if (gorev.IsCompleted)
                    TaskService.UncompleteTask(gorev.Id);
                else
                    TaskService.CompleteTask(gorev.Id);
                BuildWeekView();
            };
            kart.Controls.Add(btnToggle);

            // Sil butonu
            Button btnSil = new Button();
            btnSil.Text = "✕";
            btnSil.Font = new Font("Segoe UI", 8);
            btnSil.Size = new Size(30, 24);
            btnSil.Location = new Point(44, 46);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Color.FromArgb(239, 68, 68);
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += (s, e) =>
            {
                DialogResult sonuc = MessageBox.Show(
                    "Bu görevi silmek istediğine emin misin?",
                    "Görevi Sil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (sonuc == DialogResult.Yes)
                {
                    TaskService.DeleteTask(gorev.Id);
                    BuildWeekView();
                }
            };
            kart.Controls.Add(btnSil);

            return kart;
        }



        private void ApplyTheme()
        {
            this.BackColor = clrBackground;
            headerPanel.BackColor = clrHeader;
            contentPanel.BackColor = clrBackground;
        }

        // ── EVENT HANDLER'LAR ─────────────────────────────────────
        private void BtnMonth_Click(object sender, EventArgs e)
        {
            using (MonthlyView form = new MonthlyView())
            {
                form.ShowDialog();
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (AddTaskForm form = new AddTaskForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    BuildWeekView();
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
        public MainForm()
        {
            InitializeComponent();
            BuildUI();
            ApplyTheme();
            BuildWeekView();
            
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        


        // Tema renkleri
        private bool isDarkMode = true;

        // Dark tema renkleri
        private Color darkBackground = Color.FromArgb(18, 18, 24);
       
        private Color darkCard = Color.FromArgb(38, 38, 48);
        private Color darkAccent = Color.FromArgb(99, 102, 241);
        private Color darkText = Color.FromArgb(240, 240, 250);
        private Color darkSubText = Color.FromArgb(140, 140, 160);

        // Light tema renkleri
        private Color lightBackground = Color.FromArgb(245, 245, 250);
        
        private Color lightCard = Color.FromArgb(255, 255, 255);
        private Color lightAccent = Color.FromArgb(99, 102, 241);
        private Color lightText = Color.FromArgb(20, 20, 30);
        private Color lightSubText = Color.FromArgb(100, 100, 120);

        private Panel contentPanel;
        private Panel headerPanel;
        

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "yApp";
            this.Size = new Size(1200, 750);
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            // ── HEADER ───────────────────────────────
            headerPanel = new Panel();
            headerPanel.Height = 60;
            headerPanel.Dock = DockStyle.Top;

            // ── CONTENT ──────────────────────────────
            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.AutoScroll = true;

            this.Controls.Add(contentPanel);
            this.Controls.Add(headerPanel);

            this.ResumeLayout();
            BuildHeader();
           
        }

        private void BuildHeader()
        {
            //logo 
            // Logo resmi
            PictureBox pbLogo = new PictureBox();
            pbLogo.Size = new Size(150, 70);
            pbLogo.Location = new Point(15, 12);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.Image = Image.FromFile(
                System.IO.Path.Combine(Application.StartupPath, "yapp.png"));
            headerPanel.Controls.Add(pbLogo);

            // Ay butonu
            Button btnMonth = new Button();
            btnMonth.Name = "btnMonth";
            btnMonth.Text = DateTime.Now.ToString("MMMM yyyy",
                new System.Globalization.CultureInfo("tr-TR")).ToUpper();
            btnMonth.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnMonth.Size = new Size(130, 32);
            btnMonth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMonth.FlatStyle = FlatStyle.Flat;
            btnMonth.FlatAppearance.BorderSize = 1;
            btnMonth.Cursor = Cursors.Hand;
            btnMonth.Click += BtnMonth_Click;
            headerPanel.Controls.Add(btnMonth);

            // Tema toggle butonu
            Button btnTheme = new Button();
            btnTheme.Name = "btnTheme";
            btnTheme.Text = "Açık Tema";
            btnTheme.Font = new Font("Segoe UI", 9);
            btnTheme.Size = new Size(100, 32);
            btnTheme.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTheme.FlatStyle = FlatStyle.Flat;
            btnTheme.FlatAppearance.BorderSize = 1;
            btnTheme.Cursor = Cursors.Hand;
            btnTheme.Click += BtnTheme_Click;
            headerPanel.Controls.Add(btnTheme);

            // Yeni görev ekle butonu
            Button btnAdd = new Button();
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "+ Yeni Görev";
            btnAdd.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnAdd.Size = new Size(120, 32);
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.BackColor = darkAccent;
            btnAdd.ForeColor = Color.White;
            btnAdd.Click += BtnAdd_Click;
            headerPanel.Controls.Add(btnAdd);

            this.Shown += (s, e) =>
            {
                btnAdd.Location = new Point(headerPanel.Width - 140, 14);
                btnTheme.Location = new Point(headerPanel.Width - 250, 14);
                btnMonth.Location = new Point(headerPanel.Width - 395, 14); 
            };
        }

        private void BuildWeekView()
        {
            contentPanel.Controls.Clear();

            // Haftanın başlangıcını bul (Pazartesi)
            DateTime bugun = DateTime.Today;
            int fark = (int)bugun.DayOfWeek - (int)DayOfWeek.Monday;
            if (fark < 0) fark += 7;
            DateTime haftaBaslangic = bugun.AddDays(-fark);

            string[] gunIsimleri = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };

            int kolonGenisligi = (contentPanel.Width - 20) / 7;

            for (int i = 0; i < 7; i++)
            {
                DateTime gun = haftaBaslangic.AddDays(i);
                bool bugunMu = gun.Date == bugun.Date;

                // ── GÜN KOLONU ──────────────────────────
                Panel gunPanel = new Panel();
                gunPanel.Location = new Point(i * kolonGenisligi + 10, 10);
                gunPanel.Size = new Size(kolonGenisligi - 5, contentPanel.Height - 20);
                gunPanel.BackColor = bugunMu
                    ? (isDarkMode ? Color.FromArgb(45, 45, 65) : Color.FromArgb(235, 235, 255))
                    : (isDarkMode ? Color.FromArgb(28, 28, 36) : Color.FromArgb(245, 245, 250));
                gunPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
                contentPanel.Controls.Add(gunPanel);

                // ── GÜN BAŞLIĞI ─────────────────────────
                Panel baslikPanel = new Panel();
                baslikPanel.Dock = DockStyle.Top;
                baslikPanel.Height = 55;
                baslikPanel.BackColor = bugunMu
                    ? darkAccent
                    : (isDarkMode ? Color.FromArgb(38, 38, 52) : Color.FromArgb(225, 225, 240));
                gunPanel.Controls.Add(baslikPanel);

                // Gün adı
                Label lblGunAdi = new Label();
                lblGunAdi.Text = gunIsimleri[i];
                lblGunAdi.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                lblGunAdi.ForeColor = bugunMu ? Color.White
                    : (isDarkMode ? Color.FromArgb(180, 180, 200) : Color.FromArgb(80, 80, 100));
                lblGunAdi.Location = new Point(8, 8);
                lblGunAdi.AutoSize = true;
                baslikPanel.Controls.Add(lblGunAdi);

                // Tarih
                Label lblTarih = new Label();
                lblTarih.Text = gun.ToString("dd MMM",
                    new System.Globalization.CultureInfo("tr-TR"));
                lblTarih.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblTarih.ForeColor = bugunMu ? Color.White
                    : (isDarkMode ? Color.FromArgb(220, 220, 240) : Color.FromArgb(40, 40, 60));
                lblTarih.Location = new Point(8, 28);
                lblTarih.AutoSize = true;
                baslikPanel.Controls.Add(lblTarih);

                // ── O GÜNE AİT GÖREVLER ─────────────────
                List<yappItem> gorevler = TaskService.GetTasksByDay(gun);
                int gorevY = 10;

                Panel gorevlerPanel = new Panel();
                gorevlerPanel.Location = new Point(0, 60);
                gorevlerPanel.Size = new Size(gunPanel.Width, gunPanel.Height - 60);
                gorevlerPanel.AutoScroll = true;
                gorevlerPanel.BackColor = Color.Transparent;
                gunPanel.Controls.Add(gorevlerPanel);

                foreach (yappItem gorev in gorevler)
                {
                    Panel gorevKart = CreateDayTaskCard(gorev, kolonGenisligi - 15);
                    gorevKart.Location = new Point(5, gorevY);
                    gorevlerPanel.Controls.Add(gorevKart);
                    gorevY += gorevKart.Height + 5;
                }
            }
        }

        private Panel CreateDayTaskCard(yappItem gorev, int genislik)
        {
            Color cardBg = gorev.IsCompleted
                ? (isDarkMode ? Color.FromArgb(30, 30, 40) : Color.FromArgb(240, 240, 245))
                : (isDarkMode ? Color.FromArgb(48, 48, 62) : Color.FromArgb(255, 255, 255));

            Color textColor = gorev.IsCompleted
                ? (isDarkMode ? Color.FromArgb(100, 100, 120) : Color.FromArgb(160, 160, 180))
                : (isDarkMode ? Color.FromArgb(220, 220, 240) : Color.FromArgb(30, 30, 50));

            Panel kart = new Panel();
            kart.Size = new Size(genislik, 60);
            kart.BackColor = cardBg;

            // Sol renkli çizgi
            Panel solCizgi = new Panel();
            solCizgi.Size = new Size(3, 60);
            solCizgi.Location = new Point(0, 0);
            solCizgi.BackColor = gorev.IsCompleted
                ? Color.FromArgb(100, 100, 120)
                : darkAccent;
            kart.Controls.Add(solCizgi);

            // Görev başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = new Font("Segoe UI", 8,
                gorev.IsCompleted ? FontStyle.Strikeout : FontStyle.Regular);
            lblBaslik.ForeColor = textColor;
            lblBaslik.Location = new Point(10, 8);
            lblBaslik.Size = new Size(genislik - 15, 18);
            kart.Controls.Add(lblBaslik);

            // Tamamla / Geri Al butonu
            Button btnToggle = new Button();
            btnToggle.Text = gorev.IsCompleted ? "↩" : "✔";
            btnToggle.Font = new Font("Segoe UI", 8);
            btnToggle.Size = new Size(28, 22);
            btnToggle.Location = new Point(10, 30);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.BackColor = gorev.IsCompleted
                ? Color.FromArgb(239, 68, 68)
                : darkAccent;
            btnToggle.ForeColor = Color.White;
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Tag = gorev.Id;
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
            btnSil.Size = new Size(28, 22);
            btnSil.Location = new Point(42, 30);
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.BackColor = Color.FromArgb(239, 68, 68);
            btnSil.ForeColor = Color.White;
            btnSil.Cursor = Cursors.Hand;
            btnSil.Tag = gorev.Id;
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
            Color bg = isDarkMode ? darkBackground : lightBackground;
            
            Color text = isDarkMode ? darkText : lightText;
            Color subText = isDarkMode ? darkSubText : lightSubText;

            this.BackColor = bg;
            //sidebarPanel.BackColor = sidebar;
           
            contentPanel.BackColor = bg;

            

            // Header kontrolleri
            foreach (Control ctrl in headerPanel.Controls)
            {
                ctrl.ForeColor = text;
                if (ctrl is Button btn && btn.Name != "btnAdd")
                {
                    
                    btn.FlatAppearance.BorderColor = isDarkMode
                        ? Color.FromArgb(70, 70, 90)
                        : Color.FromArgb(200, 200, 220);
                }
            }

            // Tema butonunu güncelle
            Button themeBtn = (Button)headerPanel.Controls["btnTheme"];
            if (themeBtn != null)
                themeBtn.Text = isDarkMode ? "☀ Açık Tema" : "🌙 Koyu Tema";
        }

        // ── EVENT HANDLER'LAR ─────────────────────────────────────

        private void BtnTheme_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
        }

        private void BtnMonth_Click(object sender, EventArgs e)
        {
            using (MonthlyView form = new MonthlyView(isDarkMode))
            {
                form.ShowDialog();
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (AddTaskForm form = new AddTaskForm(isDarkMode))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    BuildWeekView();
                }
            }
        }
       

        

 

    }


}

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

namespace yApp.Forms
{
    public partial class MonthlyView : Form
    {

        private bool isDarkMode;

        private Color darkBackground = Color.FromArgb(18, 18, 24);
        private Color darkCard = Color.FromArgb(38, 38, 48);
        private Color darkAccent = Color.FromArgb(99, 102, 241);
        private Color darkText = Color.FromArgb(240, 240, 250);
        private Color darkSubText = Color.FromArgb(140, 140, 160);
        private Color darkHeader = Color.FromArgb(28, 28, 36);

        private Color lightBackground = Color.FromArgb(245, 245, 250);
        private Color lightCard = Color.FromArgb(255, 255, 255);
        private Color lightAccent = Color.FromArgb(99, 102, 241);
        private Color lightText = Color.FromArgb(20, 20, 30);
        private Color lightSubText = Color.FromArgb(100, 100, 120);
        private Color lightHeader = Color.FromArgb(255, 255, 255);

        private Panel leftPanel;
        private Panel rightPanel;

        public MonthlyView(bool darkMode)
        {
            InitializeComponent();
            isDarkMode = darkMode;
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
            rightPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left |
                                AnchorStyles.Bottom | AnchorStyles.Right;
            this.Controls.Add(rightPanel);

            // Ayırıcı çizgi
            Panel ayirici = new Panel();
            ayirici.Location = new Point(519, 0);
            ayirici.Size = new Size(1, this.ClientSize.Height);
            ayirici.BackColor = isDarkMode
                ? Color.FromArgb(50, 50, 65)
                : Color.FromArgb(210, 210, 230);
            this.Controls.Add(ayirici);

            this.ResumeLayout();

            BuildLeftPanel();
            BuildRightPanel();
        }

        private void BuildLeftPanel()
        {
            DateTime bugun = DateTime.Today;
            CultureInfo trCulture = new CultureInfo("tr-TR");

            // Ay başlığı
            Label lblAy = new Label();
            lblAy.Text = bugun.ToString("MMMM yyyy", trCulture).ToUpper();
            lblAy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblAy.ForeColor = darkAccent;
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
                lblGun.ForeColor = isDarkMode
                    ? Color.FromArgb(140, 140, 160)
                    : Color.FromArgb(100, 100, 120);
                lblGun.Size = new Size(kareBoyutu, 20);
                lblGun.Location = new Point(baslangicX + i * kareBoyutu, baslangicY);
                lblGun.TextAlign = ContentAlignment.MiddleCenter;
                leftPanel.Controls.Add(lblGun);
            }

            // Ayın ilk günü hangi gün?
            DateTime ayinIlkGunu = new DateTime(bugun.Year, bugun.Month, 1);
            int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
            // Pazartesi = 0 olacak şekilde düzelt
            ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

            // Ayın kaç günü var?
            int ayinGunSayisi = DateTime.DaysInMonth(bugun.Year, bugun.Month);

            int gunY = baslangicY + 28;

            for (int gun = 1; gun <= ayinGunSayisi; gun++)
            {
                int toplamIndex = ilkGunIndex + gun - 1;
                int satir = toplamIndex / 7;
                int sutun = toplamIndex % 7;

                bool bugunMu = gun == bugun.Day;

                // Gün karesi
                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                gunKare.Location = new Point(
                    baslangicX + sutun * kareBoyutu + 2,
                    gunY + satir * kareBoyutu + 2);
                gunKare.BackColor = bugunMu
                    ? darkAccent
                    : (isDarkMode ? Color.FromArgb(38, 38, 48) : Color.FromArgb(255, 255, 255));
                gunKare.Cursor = Cursors.Hand;

                // Gün numarası
                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 10,
                    bugunMu ? FontStyle.Bold : FontStyle.Regular);
                lblGunNo.ForeColor = bugunMu ? Color.White
                    : (isDarkMode ? Color.FromArgb(220, 220, 240) : Color.FromArgb(40, 40, 60));
                lblGunNo.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                gunKare.Controls.Add(lblGunNo);

                leftPanel.Controls.Add(gunKare);
            }
        }

        private void BuildRightPanel()
        {
            // Sağ panel içeriği sonra eklenecek
            Label lblYakinda = new Label();
            lblYakinda.Text = "Burası yakında dolacak...";
            lblYakinda.Font = new Font("Segoe UI", 11);
            lblYakinda.ForeColor = isDarkMode
                ? Color.FromArgb(140, 140, 160)
                : Color.FromArgb(100, 100, 120);
            lblYakinda.Location = new Point(20, 20);
            lblYakinda.AutoSize = true;
            rightPanel.Controls.Add(lblYakinda);
        }

        private void ApplyTheme()
        {
            Color bg = isDarkMode ? darkBackground : lightBackground;

            this.BackColor = bg;
            leftPanel.BackColor = bg;
            rightPanel.BackColor = isDarkMode
                ? Color.FromArgb(22, 22, 30)
                : Color.FromArgb(250, 250, 255);
        }
    }

}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    public partial class MonthlyTaskForm : Form
    {
        private Color clrBackground = Color.FromArgb(235, 240, 233); //   245, 242, 235
        private Color clrAccent = Color.FromArgb(254, 111, 18);
        private Color clrText = Color.FromArgb(72, 83, 68);
        private Color clrSubText = Color.FromArgb(120, 133, 116);
        private Color clrBorder = Color.FromArgb(200, 195, 180);
        private Color clrInput = Color.White;

        private TextBox txtTitle;
        private Panel pnlColorPicker;
        private Panel pnlCalendar;
        private Button btnSave;

        private Color secilenRenk = Color.FromArgb(99, 102, 241);
        private List<int> secilenGunler = new List<int>();
        private string yearMonth;
        private MonthlyTaskItem duzenlenecekGorev = null;

        private Color[] renkler = new Color[]
        {
            Color.FromArgb(99, 102, 241), // MOR
            Color.FromArgb(224, 30, 0), // RED 
            Color.FromArgb(34, 197, 94), // YEŞİL
            Color.FromArgb(0, 66, 173), // MAVİ   59, 130, 246
            Color.FromArgb(249, 115, 22), // TURUNCU
            Color.FromArgb(236, 72, 153), // PEMBE 
            Color.FromArgb(234, 179, 8), // SARI
            Color.FromArgb(20, 184, 166), // CYAN
        };

        private Panel secilenRenkPanel = null;

        public MonthlyTaskForm(string yearMonth, MonthlyTaskItem gorev = null)
        {
            InitializeComponent();
            this.yearMonth = yearMonth;
            this.duzenlenecekGorev = gorev;
            BuildUI();

            if (duzenlenecekGorev != null)
            {
                txtTitle.Text = duzenlenecekGorev.Title;

                Color mevcutRenk = ColorTranslator.FromHtml(duzenlenecekGorev.Color);
                foreach (Control ctrl in pnlColorPicker.Controls)
                {
                    if (ctrl is Panel p && p.BackColor == mevcutRenk)
                    {
                        if (secilenRenkPanel != null)
                            secilenRenkPanel.Tag = false;
                        p.Tag = true;
                        secilenRenkPanel = p;
                        secilenRenk = mevcutRenk;
                        p.Invalidate();
                    }
                }

                secilenGunler = new List<int>(duzenlenecekGorev.Days);
                foreach (Control ctrl in pnlCalendar.Controls)
                {
                    if (ctrl is Panel gunKare && gunKare.Tag is int gun
                        && secilenGunler.Contains(gun))
                    {
                        gunKare.BackColor = secilenRenk;
                        foreach (Control c in gunKare.Controls)
                            if (c is Label lbl)
                                lbl.ForeColor = Color.White;
                    }
                }
            }
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "Add Monthly Plans";
            this.Size = new Size(440, 640);
            this.MinimumSize = new Size(440, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = clrBackground;

            // ── HEADER ŞERİDİ ────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = clrAccent;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Monthly Plans";
            lblHeader.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(80, 15);
            headerPanel.Controls.Add(lblHeader);

            // ── GÖREV TANIMI ─────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TASK DESCRIPTION";
            lblTitleSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTitleSmall.ForeColor = clrSubText;
            lblTitleSmall.Location = new Point(25, 80);
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 11);
            txtTitle.Location = new Point(25, 98);
            txtTitle.Size = new Size(445, 28);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = clrBackground;
            txtTitle.ForeColor = clrText;
            this.Controls.Add(txtTitle);

            // Input altı çizgi
            Panel inputCizgi = new Panel();
            inputCizgi.Location = new Point(25, 128);
            inputCizgi.Size = new Size(390, 1);
            inputCizgi.BackColor = clrAccent;
            this.Controls.Add(inputCizgi);

            // ── RENK SEÇİMİ ──────────────────────────
            Label lblRenk = new Label();
            lblRenk.Text = "SELECT COLOR";
            lblRenk.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRenk.ForeColor = clrSubText;
            lblRenk.Location = new Point(25, 148);
            lblRenk.AutoSize = true;
            this.Controls.Add(lblRenk);

            pnlColorPicker = new Panel();
            pnlColorPicker.Location = new Point(25, 165);
            pnlColorPicker.Size = new Size(400, 40);
            pnlColorPicker.BackColor = clrBackground;
            this.Controls.Add(pnlColorPicker);

            for (int i = 0; i < renkler.Length; i++)
            {
                int idx = i;
                Panel daire = new Panel();
                daire.Size = new Size(36, 36);
                daire.Location = new Point(i * 48, 4);
                daire.BackColor = renkler[i];
                daire.Cursor = Cursors.Hand;
                daire.Tag = (i == 0);

                // Yuvarlak daire şekli + tik çizimi
                daire.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    // Daire çiz
                    using (SolidBrush brush = new SolidBrush(daire.BackColor))
                        e.Graphics.FillEllipse(brush, 0, 0,
                            daire.Width - 1, daire.Height - 1);

                    // Seçiliyse tik çiz
                    if (daire.Tag is bool secili && secili)
                    {
                        using (Pen tikPen = new Pen(Color.White, 2.5f))
                        {
                            tikPen.LineJoin = LineJoin.Round;
                            tikPen.StartCap = LineCap.Round;
                            tikPen.EndCap = LineCap.Round;
                            e.Graphics.DrawLines(tikPen, new Point[]
                            {
                                new Point(8, 18),
                                new Point(14, 24),
                                new Point(26, 11)
                            });
                        }
                    }
                };

                daire.Region = new Region(new Rectangle(0, 0, 36, 36));
                GraphicsPath dairePath = new GraphicsPath();
                dairePath.AddEllipse(0, 0, 35, 35);
                daire.Region = new Region(dairePath);

                daire.Click += (s, e) =>
                {
                    if (secilenRenkPanel != null)
                    {
                        secilenRenkPanel.Tag = false;
                        secilenRenkPanel.Invalidate();
                    }
                    daire.Tag = true;
                    daire.Invalidate();
                    secilenRenkPanel = daire;
                    secilenRenk = renkler[idx];
                };

                if (i == 0)
                    secilenRenkPanel = daire;

                pnlColorPicker.Controls.Add(daire);
            }

            // ── TAKVİM ───────────────────────────────
            Label lblTakvim = new Label();
            lblTakvim.Text = "SELECT DAYS";
            lblTakvim.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTakvim.ForeColor = clrSubText;
            lblTakvim.Location = new Point(25, 225);
            lblTakvim.AutoSize = true;
            this.Controls.Add(lblTakvim);

            pnlCalendar = new Panel();
            pnlCalendar.Location = new Point(30, 242);
            pnlCalendar.Size = new Size(445, 290);
            pnlCalendar.BackColor = clrBackground;
            this.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── VAZGEÇ BUTONU ─────────────────────────
            Button btnVazgec = new Button();
            btnVazgec.Text = "Cancel";
            btnVazgec.Font = new Font("Segoe UI", 10);
            btnVazgec.Size = new Size(100, 38);
            btnVazgec.Location = new Point(20, 540);
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.FlatAppearance.BorderSize = 0;
            btnVazgec.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 225, 210);
            btnVazgec.BackColor = clrBackground;
            btnVazgec.ForeColor = clrSubText;
            btnVazgec.Cursor = Cursors.Hand;
            btnVazgec.Click += (s, e) => this.Close();
            this.Controls.Add(btnVazgec);

            // Vazgeç altı çizgi
            Panel vazgecCizgi = new Panel();
            vazgecCizgi.Location = new Point(25, 580);
            vazgecCizgi.Size = new Size(85, 2);
            vazgecCizgi.BackColor = clrSubText;
            this.Controls.Add(vazgecCizgi);

            // ── KAYDET BUTONU ─────────────────────────
            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(130, 42);
            btnSave.Location = new Point(280, 540);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(220, 95, 10);
            btnSave.BackColor = clrAccent;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            // Yuvarlak köşe efekti
            btnSave.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                GraphicsPath path = new GraphicsPath();
                int r = 20;
                Rectangle rect = new Rectangle(0, 0,
                    btnSave.Width - 1, btnSave.Height - 1);
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                btnSave.Region = new Region(path);

                using (SolidBrush brush = new SolidBrush(clrAccent))
                    e.Graphics.FillPath(brush, path);

                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(btnSave.Text,
                        btnSave.Font, textBrush, btnSave.ClientRectangle, sf);
                }
            };

            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            this.ResumeLayout();
        }

        private void BuildCalendar()
        {
            pnlCalendar.Controls.Clear();

            DateTime bugun = DateTime.Today;
            int yil = int.Parse(yearMonth.Split('-')[0]);
            int ay = int.Parse(yearMonth.Split('-')[1]);
            DateTime ayinIlkGunu = new DateTime(yil, ay, 1);
            int ayinGunSayisi = DateTime.DaysInMonth(yil, ay);

            int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
            ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

            string[] gunBasliklari = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            int kareBoyutu = 46;
            int baslangicX = 15;

            // Gün başlıkları
            for (int i = 0; i < 7; i++)
            {
                Label lbl = new Label();
                lbl.Text = gunBasliklari[i];
                lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lbl.ForeColor = clrAccent;
                lbl.Size = new Size(kareBoyutu, 20);
                lbl.Location = new Point(baslangicX + i * kareBoyutu, 0);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                pnlCalendar.Controls.Add(lbl);
            }

            // Günler
            for (int gun = 1; gun <= ayinGunSayisi; gun++)
            {
                int toplamIndex = ilkGunIndex + gun - 1;
                int satir = toplamIndex / 7;
                int sutun = toplamIndex % 7;
                bool bugunMu = gun == bugun.Day
                    && yil == bugun.Year && ay == bugun.Month;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                gunKare.Location = new Point(
                    baslangicX + sutun * kareBoyutu + 2,
                    25 + satir * kareBoyutu);
                gunKare.BackColor = bugunMu
                    ? clrAccent
                    : Color.FromArgb(232, 228, 218);
                gunKare.Cursor = Cursors.Hand;
                gunKare.Tag = gun;

                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 9,
                    bugunMu ? FontStyle.Bold : FontStyle.Regular);
                lblGunNo.ForeColor = bugunMu ? Color.White : clrText;
                lblGunNo.Size = gunKare.Size;
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                lblGunNo.Tag = gun;
                gunKare.Controls.Add(lblGunNo);

                gunKare.Click += GunKare_Click;
                lblGunNo.Click += GunKare_Click;

                pnlCalendar.Controls.Add(gunKare);
            }
        }

        private void GunKare_Click(object sender, EventArgs e)
        {
            Panel gunKare = sender is Label
                ? ((Label)sender).Parent as Panel
                : sender as Panel;

            if (gunKare == null || !(gunKare.Tag is int)) return;

            int gun = (int)gunKare.Tag;
            int yil = int.Parse(yearMonth.Split('-')[0]);
            int ay = int.Parse(yearMonth.Split('-')[1]);
            bool bugunMu = gun == DateTime.Today.Day
                && yil == DateTime.Today.Year
                && ay == DateTime.Today.Month;

            if (secilenGunler.Contains(gun))
            {
                secilenGunler.Remove(gun);
                gunKare.BackColor = bugunMu
                    ? clrAccent : Color.FromArgb(232, 228, 218);
                foreach (Control ctrl in gunKare.Controls)
                    if (ctrl is Label lbl)
                        lbl.ForeColor = bugunMu ? Color.White : clrText;
            }
            else
            {
                secilenGunler.Add(gun);
                gunKare.BackColor = secilenRenk;
                foreach (Control ctrl in gunKare.Controls)
                    if (ctrl is Label lbl)
                        lbl.ForeColor = Color.White;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task description.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenGunler.Count == 0)
            {
                MessageBox.Show("Please select at least one day.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MonthlyTaskItem task = new MonthlyTaskItem();
            task.Title = txtTitle.Text.Trim();
            task.Color = ColorTranslator.ToHtml(secilenRenk);
            task.Days = secilenGunler;
            task.YearMonth = yearMonth;

            if (duzenlenecekGorev != null)
            {
                task.Id = duzenlenecekGorev.Id;
                MonthlyTaskService.UpdateMonthlyTask(task);
            }
            else
            {
                MonthlyTaskService.AddMonthlyTask(task);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

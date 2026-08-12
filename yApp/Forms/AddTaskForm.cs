using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class AddTaskForm : Form
    {
        private Color clrBackground = Color.FromArgb(235, 240, 233);
        private Color clrAccent = Color.FromArgb(108, 120, 104);
        private Color clrHeader = Color.FromArgb(254, 112, 2); //254, 112, 2
        private Color clrText = Color.FromArgb(60, 50, 45);
        private Color clrSubText = Color.FromArgb(120, 120, 110);
        private Color clrBorder = Color.FromArgb(200, 195, 180);

        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkIsRecurring;
        private CheckedListBox clbRecurringDays;
        private Label lblRecurringDays;
        private Panel pnlCalendar;
        //private Panel pnlRecurring;
        private Label lblSecilenGun;
        private Button btnSave;

        private DateTime secilenTarih = DateTime.Today;
        private Panel secilenGunKare = null;
        private bool isUpdating = false;

        public AddTaskForm()
        {
            InitializeComponent();
            BuildUI();
        }

        public AddTaskForm(DateTime tarih) : this()
        {
            secilenTarih = tarih;
            BuildCalendar();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "Add Task";
            this.Size = new Size(560, 650);
            this.MinimumSize = new Size(560, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = clrBackground;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = clrHeader;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Add New Task";
            lblHeader.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 12);
            headerPanel.Controls.Add(lblHeader);

            // ── SOL KISIM — GÖREV BİLGİLERİ ─────────
            Panel solPanel = new Panel();
            solPanel.Location = new Point(0, 55);
            solPanel.Size = new Size(280, 480);
            solPanel.BackColor = clrBackground;
            this.Controls.Add(solPanel);

            // Görev adı
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TASK NAME";
            lblTitleSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTitleSmall.ForeColor = clrSubText;
            lblTitleSmall.Location = new Point(20, 15);
            lblTitleSmall.AutoSize = true;
            solPanel.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.Location = new Point(20, 33);
            txtTitle.Size = new Size(240, 24);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = clrBackground;
            txtTitle.ForeColor = clrText;
            solPanel.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = new Point(20, 58);
            titleCizgi.Size = new Size(240, 1);
            titleCizgi.BackColor = clrAccent;
            solPanel.Controls.Add(titleCizgi);

            // Açıklama
            Label lblDescSmall = new Label();
            lblDescSmall.Text = "DESCRIPTION";
            lblDescSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblDescSmall.ForeColor = clrSubText;
            lblDescSmall.Location = new Point(20, 75);
            lblDescSmall.AutoSize = true;
            solPanel.Controls.Add(lblDescSmall);

            txtDescription = new TextBox();
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Location = new Point(20, 93);
            txtDescription.Size = new Size(240, 60);
            txtDescription.Multiline = true;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.BackColor = clrBackground;
            txtDescription.ForeColor = clrText;
            solPanel.Controls.Add(txtDescription);

            Panel descCizgi = new Panel();
            descCizgi.Location = new Point(20, 155);
            descCizgi.Size = new Size(240, 1);
            descCizgi.BackColor = clrBorder;
            solPanel.Controls.Add(descCizgi);

            // Tekrarlayan görev checkbox
            chkIsRecurring = new CheckBox();
            chkIsRecurring.Text = "Recurring Task";
            chkIsRecurring.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            chkIsRecurring.ForeColor = clrText;
            chkIsRecurring.BackColor = clrBackground;
            chkIsRecurring.Location = new Point(20, 175);
            chkIsRecurring.Size = new Size(150, 24);
            chkIsRecurring.CheckedChanged += ChkIsRecurring_CheckedChanged;
            solPanel.Controls.Add(chkIsRecurring);

            // Tekrarlayan günler — sol panelin altında
            lblRecurringDays = new Label();
            lblRecurringDays.Text = "SELECT DAYS";
            lblRecurringDays.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRecurringDays.ForeColor = clrSubText;
            lblRecurringDays.Location = new Point(20, 210);
            lblRecurringDays.AutoSize = true;
            lblRecurringDays.Visible = false;
            solPanel.Controls.Add(lblRecurringDays);

            clbRecurringDays = new CheckedListBox();
            clbRecurringDays.Font = new Font("Segoe UI", 9);
            clbRecurringDays.Location = new Point(20, 228);
            clbRecurringDays.Size = new Size(240, 200);
            clbRecurringDays.BorderStyle = BorderStyle.None;
            clbRecurringDays.BackColor = clrBackground;
            clbRecurringDays.ForeColor = clrText;
            clbRecurringDays.CheckOnClick = true;
            clbRecurringDays.Items.AddRange(new object[]
            {
                "Every Day",
                "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday", "Sunday"
            });
            clbRecurringDays.Visible = false;
            clbRecurringDays.ItemCheck += ClbRecurringDays_ItemCheck;
            solPanel.Controls.Add(clbRecurringDays);

            // ── SAĞ KISIM — TAKVİM ───────────────────
            Panel sagPanel = new Panel();
            sagPanel.Location = new Point(275, 55);
            sagPanel.Size = new Size(280, 480);
            sagPanel.BackColor = clrBackground;
            this.Controls.Add(sagPanel);

            // Seçilen gün göstergesi
            Label lblTakvim = new Label();
            lblTakvim.Text = "SELECT DATE";
            lblTakvim.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTakvim.ForeColor = clrSubText;
            lblTakvim.Location = new Point(5, 15);
            lblTakvim.AutoSize = true;
            sagPanel.Controls.Add(lblTakvim);

            lblSecilenGun = new Label();
            lblSecilenGun.Text = DateTime.Today.ToString("dd MMM yyyy",
                new CultureInfo("en-US"));
            lblSecilenGun.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSecilenGun.ForeColor = clrHeader;
            lblSecilenGun.Location = new Point(5, 30);
            lblSecilenGun.AutoSize = true;
            sagPanel.Controls.Add(lblSecilenGun);

            // Takvim paneli
            pnlCalendar = new Panel();
            pnlCalendar.Location = new Point(0, 55);
            pnlCalendar.Size = new Size(275, 250);
            pnlCalendar.BackColor = clrBackground;
            sagPanel.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── AYIRICI ──────────────────────────────
            Panel ayirici = new Panel();
            ayirici.Location = new Point(272, 55);
            ayirici.Size = new Size(1, 510);
            ayirici.BackColor = clrBorder;
            this.Controls.Add(ayirici);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = new Point(0, 565);
            altPanel.Size = new Size(560, 55);
            altPanel.BackColor = Color.FromArgb(220, 225, 218);
            this.Controls.Add(altPanel);

            // Cancel butonu
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.Size = new Size(90, 32);
            btnCancel.Location = new Point(15, 11);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(220, 225, 218);
            btnCancel.ForeColor = clrSubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            // Add Task butonu
            btnSave = new Button();
            btnSave.Text = "Add Task";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(120, 36);
            btnSave.Location = new Point(425, 9);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrHeader;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;

            // Yuvarlak köşe
            btnSave.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                GraphicsPath path = new GraphicsPath();
                int r = 16;
                Rectangle rect = new Rectangle(0, 0,
                    btnSave.Width - 1, btnSave.Height - 1);
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                btnSave.Region = new Region(path);
                using (SolidBrush brush = new SolidBrush(clrHeader))
                    e.Graphics.FillPath(brush, path);
                using (SolidBrush tb = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(btnSave.Text,
                        btnSave.Font, tb,
                        btnSave.ClientRectangle, sf);
                }
            };
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            this.ResumeLayout();
        }

        private void BuildCalendar()
        {
            pnlCalendar.Controls.Clear();

            DateTime bugun = DateTime.Today;
            DateTime ayinIlkGunu = new DateTime(
                secilenTarih.Year, secilenTarih.Month, 1);
            int ayinGunSayisi = DateTime.DaysInMonth(
                secilenTarih.Year, secilenTarih.Month);

            int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
            ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

            string[] gunBasliklari = { "Mo", "Tu", "We",
                "Th", "Fr", "Sa", "Su" };
            int kareBoyutu = 34;
            int baslangicX = 5;

            // Önceki ay butonu
            Button btnOncekiAy = new Button();
            btnOncekiAy.Text = "‹";
            btnOncekiAy.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnOncekiAy.Size = new Size(26, 24);
            btnOncekiAy.Location = new Point(baslangicX, 0);
            btnOncekiAy.FlatStyle = FlatStyle.Flat;
            btnOncekiAy.FlatAppearance.BorderSize = 0;
            btnOncekiAy.BackColor = clrBackground;
            btnOncekiAy.ForeColor = clrAccent;
            btnOncekiAy.Cursor = Cursors.Hand;
            btnOncekiAy.Click += (s, e) =>
            {
                secilenTarih = new DateTime(
                    secilenTarih.Year, secilenTarih.Month, 1)
                    .AddMonths(-1);
                BuildCalendar();
            };
            pnlCalendar.Controls.Add(btnOncekiAy);

            // Ay başlığı
            Label lblAy = new Label();
            lblAy.Text = secilenTarih.ToString("MMM yyyy",
                new CultureInfo("en-US")).ToUpper();
            lblAy.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblAy.ForeColor = clrText;
            lblAy.Size = new Size(180, 24);
            lblAy.Location = new Point(baslangicX + 28, 2);
            lblAy.TextAlign = ContentAlignment.MiddleCenter;
            pnlCalendar.Controls.Add(lblAy);

            // Sonraki ay butonu
            Button btnSonrakiAy = new Button();
            btnSonrakiAy.Text = "›";
            btnSonrakiAy.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSonrakiAy.Size = new Size(26, 24);
            btnSonrakiAy.Location = new Point(baslangicX + 210, 0);
            btnSonrakiAy.FlatStyle = FlatStyle.Flat;
            btnSonrakiAy.FlatAppearance.BorderSize = 0;
            btnSonrakiAy.BackColor = clrBackground;
            btnSonrakiAy.ForeColor = clrAccent;
            btnSonrakiAy.Cursor = Cursors.Hand;
            btnSonrakiAy.Click += (s, e) =>
            {
                secilenTarih = new DateTime(
                    secilenTarih.Year, secilenTarih.Month, 1)
                    .AddMonths(1);
                BuildCalendar();
            };
            pnlCalendar.Controls.Add(btnSonrakiAy);

            // Gün başlıkları
            for (int i = 0; i < 7; i++)
            {
                Label lbl = new Label();
                lbl.Text = gunBasliklari[i];
                lbl.Font = new Font("Segoe UI", 7, FontStyle.Bold);
                lbl.ForeColor = clrSubText;
                lbl.Size = new Size(kareBoyutu, 18);
                lbl.Location = new Point(baslangicX + i * kareBoyutu, 28);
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
                    && secilenTarih.Month == bugun.Month
                    && secilenTarih.Year == bugun.Year;

                // Takvim her zaman secilenTarih'in ayını çizdiği için gün numarası yeterli.
                bool secilenMi = gun == secilenTarih.Day;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 3, kareBoyutu - 3);
                gunKare.Location = new Point(
                    baslangicX + sutun * kareBoyutu + 1,
                    48 + satir * kareBoyutu);
                gunKare.Cursor = Cursors.Hand;
                gunKare.Tag = gun;
                gunKare.BackColor = secilenMi
                    ? clrHeader
                    : bugunMu
                        ? clrAccent
                        : Color.FromArgb(215, 222, 213);

                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 8,
                    bugunMu || secilenMi
                        ? FontStyle.Bold : FontStyle.Regular);
                lblGunNo.ForeColor = bugunMu || secilenMi
                    ? Color.White : clrText;
                lblGunNo.Size = gunKare.Size;
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                lblGunNo.Tag = gun;
                gunKare.Controls.Add(lblGunNo);

                gunKare.Click += GunKare_Click;
                lblGunNo.Click += GunKare_Click;

                if (secilenMi)
                    secilenGunKare = gunKare;

                pnlCalendar.Controls.Add(gunKare);
            }

            // Panel yüksekliğini dinamik ayarla
            int toplamSatir = ((ilkGunIndex + ayinGunSayisi - 1) / 7) + 1;
            pnlCalendar.Height = 48 + toplamSatir * kareBoyutu + 10;

            // Ay değiştirildiğinde etiket takvimle aynı tarihi göstermeli.
            if (lblSecilenGun != null)
                lblSecilenGun.Text = secilenTarih.ToString(
                    "dd MMM yyyy", new CultureInfo("en-US"));
        }

        private void GunKare_Click(object sender, EventArgs e)
        {
            Panel gunKare = sender is Label
                ? ((Label)sender).Parent as Panel
                : sender as Panel;

            if (gunKare == null || !(gunKare.Tag is int)) return;

            int gun = (int)gunKare.Tag;

            if (secilenGunKare != null)
            {
                bool eskiBugunMu = (int)secilenGunKare.Tag == DateTime.Today.Day
                    && secilenTarih.Month == DateTime.Today.Month
                    && secilenTarih.Year == DateTime.Today.Year;

                secilenGunKare.BackColor = eskiBugunMu
                    ? clrAccent
                    : Color.FromArgb(215, 222, 213);

                foreach (Control ctrl in secilenGunKare.Controls)
                    if (ctrl is Label lbl)
                    {
                        lbl.ForeColor = eskiBugunMu ? Color.White : clrText;
                        lbl.Font = new Font("Segoe UI", 8,
                            eskiBugunMu ? FontStyle.Bold : FontStyle.Regular);
                    }
            }

            gunKare.BackColor = clrHeader;
            foreach (Control ctrl in gunKare.Controls)
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                }

            secilenGunKare = gunKare;
            secilenTarih = new DateTime(
                secilenTarih.Year, secilenTarih.Month, gun);

            lblSecilenGun.Text = secilenTarih.ToString(
                "dd MMM yyyy", new CultureInfo("en-US"));
        }

        private void ChkIsRecurring_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkIsRecurring.Checked;
            lblRecurringDays.Visible = isChecked;
            clbRecurringDays.Visible = isChecked;
        }

        private void ClbRecurringDays_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (isUpdating) return;
            isUpdating = true;

            try
            {
                if (e.Index == 0)
                {
                    bool hepsiniSec = e.NewValue == CheckState.Checked;
                    for (int i = 1; i < clbRecurringDays.Items.Count; i++)
                        clbRecurringDays.SetItemChecked(i, hepsiniSec);
                }
                else
                {
                    if (e.NewValue == CheckState.Unchecked)
                        clbRecurringDays.SetItemChecked(0, false);

                    int seciliSayisi = clbRecurringDays.CheckedItems.Count;
                    if (e.NewValue == CheckState.Checked && seciliSayisi == 6)
                        clbRecurringDays.SetItemChecked(0, true);
                }
            }
            finally
            {
                isUpdating = false;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task name.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkIsRecurring.Checked && clbRecurringDays.CheckedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one day.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkIsRecurring.Checked)
            {
                List<string> gunler = new List<string>();
                bool hepsiSecili = false;

                foreach (var item in clbRecurringDays.CheckedItems)
                {
                    if (item.ToString() == "Every Day")
                        hepsiSecili = true;
                    else
                        gunler.Add(item.ToString());
                }

                if (hepsiSecili)
                    gunler = new List<string> {
                        "Monday", "Tuesday", "Wednesday",
                        "Thursday", "Friday", "Saturday", "Sunday"
                    };

                foreach (string gun in gunler)
                {
                    yappItem task = new yappItem();
                    task.Title = txtTitle.Text.Trim();
                    task.Description = txtDescription.Text.Trim();
                    task.TaskType = "Weekly";
                    task.IsRecurring = true;
                    task.RecurringPattern = gun;
                    task.CreatedDate = PazartesiGunuBul(gun);
                    TaskService.AddTask(task);
                }
            }
            else
            {
                yappItem task = new yappItem();
                task.Title = txtTitle.Text.Trim();
                task.Description = txtDescription.Text.Trim();
                task.TaskType = "Daily";
                task.IsRecurring = false;
                task.RecurringPattern = "";
                task.CreatedDate = secilenTarih;
                TaskService.AddTask(task);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private DateTime PazartesiGunuBul(string gunAdi)
        {
            Dictionary<string, DayOfWeek> gunler =
                new Dictionary<string, DayOfWeek>
            {
                { "Monday", DayOfWeek.Monday },
                { "Tuesday", DayOfWeek.Tuesday },
                { "Wednesday", DayOfWeek.Wednesday },
                { "Thursday", DayOfWeek.Thursday },
                { "Friday", DayOfWeek.Friday },
                { "Saturday", DayOfWeek.Saturday },
                { "Sunday", DayOfWeek.Sunday }
            };

            if (!gunler.ContainsKey(gunAdi)) return DateTime.Today;

            DayOfWeek hedefGun = gunler[gunAdi];
            DateTime tarih = DateTime.Today;
            int fark = ((int)hedefGun - (int)tarih.DayOfWeek + 7) % 7;
            return tarih.AddDays(fark);
        }
    }
}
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
        private Color clrHeader = Color.FromArgb(211, 120, 80);
        private Color clrText = Color.FromArgb(60, 50, 45);
        private Color clrSubText = Color.FromArgb(120, 120, 110);
        private Color clrBorder = Color.FromArgb(200, 195, 180);
        private Color clrInput = Color.White;

        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkIsRecurring;
        private CheckedListBox clbRecurringDays;
        private Label lblRecurringDays;
        private Panel pnlCalendar;
        private Label lblSecilenGun;
        private Button btnSave;

        private DateTime secilenTarih = DateTime.Today;
        private Panel secilenGunKare = null;

        public AddTaskForm()
        {
            InitializeComponent();
            BuildUI();
        }

        public AddTaskForm(DateTime tarih) : this()
        {
            secilenTarih = tarih;
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "Add Task";
            this.Size = new Size(520, 680);
            this.MinimumSize = new Size(520, 680);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = clrBackground;

            // ── HEADER ŞERİDİ ────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 45;
            headerPanel.BackColor = clrHeader;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Add New Task";
            lblHeader.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(50, 10);
            headerPanel.Controls.Add(lblHeader);

            // ── GÖREV ADI ────────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TASK NAME";
            lblTitleSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTitleSmall.ForeColor = clrSubText;
            lblTitleSmall.Location = new Point(20, 60);
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 11);
            txtTitle.Location = new Point(20, 75);
            txtTitle.Size = new Size(470, 28);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = clrBackground;
            txtTitle.ForeColor = clrText;
            this.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = new Point(20, 100);
            titleCizgi.Size = new Size(470, 1);
            titleCizgi.BackColor = clrAccent;
            this.Controls.Add(titleCizgi);

            // ── AÇIKLAMA ─────────────────────────────
            Label lblDescSmall = new Label();
            lblDescSmall.Text = "DESCRIPTION (OPTIONAL)";
            lblDescSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblDescSmall.ForeColor = clrSubText;
            lblDescSmall.Location = new Point(20, 120);
            lblDescSmall.AutoSize = true;
            this.Controls.Add(lblDescSmall);

            txtDescription = new TextBox();
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Location = new Point(20, 135);
            txtDescription.Size = new Size(470, 40);
            txtDescription.Multiline = true;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.BackColor = clrBackground;
            txtDescription.ForeColor = clrText;
            this.Controls.Add(txtDescription);

            Panel descCizgi = new Panel();
            descCizgi.Location = new Point(20, 190);
            descCizgi.Size = new Size(470, 1);
            descCizgi.BackColor = clrBorder;
            this.Controls.Add(descCizgi);

            // ── TAKVİM — GÜN SEÇİMİ ──────────────────
            Label lblTakvim = new Label();
            lblTakvim.Text = "SELECT DATE";
            lblTakvim.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTakvim.ForeColor = clrSubText;
            lblTakvim.Location = new Point(20, 225);
            lblTakvim.AutoSize = true;
            this.Controls.Add(lblTakvim);

            lblSecilenGun = new Label();
            lblSecilenGun.Text = DateTime.Today.ToString("dd MMMM yyyy",
                new CultureInfo("tr-TR"));
            lblSecilenGun.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSecilenGun.ForeColor = clrAccent;
            lblSecilenGun.Location = new Point(350, 225);
            lblSecilenGun.AutoSize = true;
            this.Controls.Add(lblSecilenGun);

            pnlCalendar = new Panel();
            pnlCalendar.Location = new Point(20, 242);
            pnlCalendar.Size = new Size(300, 230);
            pnlCalendar.BackColor = clrBackground;
            this.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── TEKRARLAYAN GÖREV ────────────────────
            chkIsRecurring = new CheckBox();
            chkIsRecurring.Text = "Recurring Task";
            chkIsRecurring.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            chkIsRecurring.ForeColor = clrText;
            chkIsRecurring.BackColor = clrBackground;
            chkIsRecurring.Location = new Point(20, 480);
            chkIsRecurring.Size = new Size(150, 24);
            chkIsRecurring.CheckedChanged += ChkIsRecurring_CheckedChanged;
            this.Controls.Add(chkIsRecurring);

            lblRecurringDays = new Label();
            lblRecurringDays.Text = "SELECT DAYS";
            lblRecurringDays.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRecurringDays.ForeColor = clrSubText;
            lblRecurringDays.Location = new Point(20, 510);
            lblRecurringDays.AutoSize = true;
            lblRecurringDays.Visible = false;
            this.Controls.Add(lblRecurringDays);

            clbRecurringDays = new CheckedListBox();
            clbRecurringDays.Font = new Font("Segoe UI", 9);
            clbRecurringDays.Location = new Point(20, 528);
            clbRecurringDays.Size = new Size(470, 90);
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
            this.Controls.Add(clbRecurringDays);

            // ── KAYDET BUTONU ─────────────────────────
            btnSave = new Button();
            btnSave.Text = "Add Task";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(130, 42);
            btnSave.Location = new Point(360, 600);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrHeader;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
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
                using (SolidBrush brush = new SolidBrush(clrHeader))
                    e.Graphics.FillPath(brush, path);
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(btnSave.Text,
                        btnSave.Font, textBrush,
                        btnSave.ClientRectangle, sf);
                }
            };
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // ── VAZGEÇ BUTONU ─────────────────────────
            Button btnVazgec = new Button();
            btnVazgec.Text = "Cancel";
            btnVazgec.Font = new Font("Segoe UI", 10);
            btnVazgec.Size = new Size(100, 38);
            btnVazgec.Location = new Point(20, 600);
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.FlatAppearance.BorderSize = 0;
            btnVazgec.BackColor = clrBackground;
            btnVazgec.ForeColor = clrSubText;
            btnVazgec.Cursor = Cursors.Hand;
            btnVazgec.Click += (s, e) => this.Close();
            this.Controls.Add(btnVazgec);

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
            int kareBoyutu = 46;
            int baslangicX = 20;

            // Ay navigasyonu
            Button btnOncekiAy = new Button();
            btnOncekiAy.Text = "‹";
            btnOncekiAy.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnOncekiAy.Size = new Size(28, 24);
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
            lblAy.Text = secilenTarih.ToString("MMMM yyyy",
                new CultureInfo("en-US")).ToUpper();
            lblAy.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAy.ForeColor = clrText;
            lblAy.Size = new Size(300, 24);
            lblAy.Location = new Point(baslangicX + 35, 2);
            lblAy.TextAlign = ContentAlignment.MiddleCenter;
            pnlCalendar.Controls.Add(lblAy);

            Button btnSonrakiAy = new Button();
            btnSonrakiAy.Text = "›";
            btnSonrakiAy.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnSonrakiAy.Size = new Size(28, 24);
            btnSonrakiAy.Location = new Point(baslangicX + 340, 0);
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
                lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lbl.ForeColor = clrSubText;
                lbl.Size = new Size(kareBoyutu, 20);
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

                bool secilenMi = gun == secilenTarih.Day;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                gunKare.Location = new Point(
                    baslangicX + sutun * kareBoyutu + 2,
                    52 + satir * kareBoyutu);
                gunKare.Cursor = Cursors.Hand;
                gunKare.Tag = gun;

                if (secilenMi)
                    gunKare.BackColor = clrHeader;
                else if (bugunMu)
                    gunKare.BackColor = clrAccent;
                else
                    gunKare.BackColor = Color.FromArgb(220, 225, 218);

                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 9,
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
        }

        private void GunKare_Click(object sender, EventArgs e)
        {
            Panel gunKare = sender is Label
                ? ((Label)sender).Parent as Panel
                : sender as Panel;

            if (gunKare == null || !(gunKare.Tag is int)) return;

            int gun = (int)gunKare.Tag;

            // Önceki seçimi temizle
            if (secilenGunKare != null)
            {
                bool eskiBugunMu = (int)secilenGunKare.Tag == DateTime.Today.Day
                    && secilenTarih.Month == DateTime.Today.Month
                    && secilenTarih.Year == DateTime.Today.Year;

                secilenGunKare.BackColor = eskiBugunMu
                    ? clrAccent
                    : Color.FromArgb(220, 225, 218);

                foreach (Control ctrl in secilenGunKare.Controls)
                    if (ctrl is Label lbl)
                    {
                        lbl.ForeColor = eskiBugunMu ? Color.White : clrText;
                        lbl.Font = new Font("Segoe UI", 9,
                            eskiBugunMu ? FontStyle.Bold : FontStyle.Regular);
                    }
            }

            // Yeni seçim
            gunKare.BackColor = clrHeader;
            foreach (Control ctrl in gunKare.Controls)
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.White;
                    lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }

            secilenGunKare = gunKare;
            secilenTarih = new DateTime(
                secilenTarih.Year, secilenTarih.Month, gun);

            lblSecilenGun.Text = secilenTarih.ToString("dd MMMM yyyy", new CultureInfo("en-US"));
        }

        private void ChkIsRecurring_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkIsRecurring.Checked;
            lblRecurringDays.Visible = isChecked;
            clbRecurringDays.Visible = isChecked;

            // Form yüksekliğini ayarla
            this.Size = isChecked
                ? new Size(520, 780)
                : new Size(520, 680);

            // Butonların konumunu güncelle
            btnSave.Location = isChecked
                ? new Point(360, 720)
                : new Point(360, 620);
        }


        private bool isUpdating = false;

        private void ClbRecurringDays_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (isUpdating) return; // sonsuz döngüyü engelle
            isUpdating = true;

            try
            {
                if (e.Index == 0)
                {
                    // Every Day seçilince tüm günleri işaretle
                    bool hepsiniSec = e.NewValue == CheckState.Checked;
                    for (int i = 1; i < clbRecurringDays.Items.Count; i++)
                        clbRecurringDays.SetItemChecked(i, hepsiniSec);
                }
                else
                {
                    // Bir gün kaldırılınca Every Day seçimini kaldır
                    if (e.NewValue == CheckState.Unchecked)
                        clbRecurringDays.SetItemChecked(0, false);

                    // 7 günün hepsi seçilince Every Day otomatik işaretle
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
                // Tekrarlayan görev — seçilen günlere ekle
                List<string> gunler = new List<string>();
                foreach (var item in clbRecurringDays.CheckedItems)
                    if (item.ToString() != "Every Day")
                        gunler.Add(item.ToString());

                // Every Day seçildiyse tüm günler
                bool hepsiSecili = false;
                foreach (var item in clbRecurringDays.CheckedItems)
                    if (item.ToString() == "Every Day")
                        hepsiSecili = true;

                if (hepsiSecili)
                    gunler = new List<string> {
                        "Monday", "Tuesday", "Wednesday",
                        "Thursday", "Friday", "Saturday", "Sunday"
                    };

                // Her seçilen gün için görev ekle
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
                // Normal görev — seçilen güne ekle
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


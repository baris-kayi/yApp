using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
        private Color clrBackground = Color.White;
        private Color clrAccent = Color.FromArgb(99, 102, 241);
        private Color clrText = Color.FromArgb(20, 20, 30);
        private Color clrSubText = Color.FromArgb(100, 100, 120);
        private Color clrBorder = Color.FromArgb(220, 220, 235);
        private Color clrInput = Color.FromArgb(245, 245, 250);

        private TextBox txtTitle;
        private Panel pnlColorPicker;
        private Panel pnlCalendar;
        private Button btnSave;
        private Button btnCancel;

        private Color secilenRenk = Color.FromArgb(99, 102, 241);
        private List<int> secilenGunler = new List<int>();
        private string yearMonth;
        private MonthlyTaskItem duzenlenecekGorev = null;

        // Renk seçenekleri
        private Color[] renkler = new Color[]
        {
        Color.FromArgb(99, 102, 241),  // Mor
        Color.FromArgb(239, 68, 68),   // Kırmızı
        Color.FromArgb(34, 197, 94),   // Yeşil
        Color.FromArgb(59, 130, 246),  // Mavi
        Color.FromArgb(249, 115, 22),  // Turuncu
        Color.FromArgb(236, 72, 153),  // Pembe
        Color.FromArgb(234, 179, 8),   // Sarı
        Color.FromArgb(20, 184, 166),  // Turkuaz
        };

        private Panel secilenRenkPanel = null;


        public MonthlyTaskForm(string yearMonth, MonthlyTaskItem gorev = null)
        {
            InitializeComponent();
            this.yearMonth = yearMonth;
            this.duzenlenecekGorev = gorev;
            BuildUI();
            ApplyTheme();


            // Düzenleme modunda mevcut verileri doldur
            if (duzenlenecekGorev != null)
            {
                this.Text = "Görevi Düzenle";
                txtTitle.Text = duzenlenecekGorev.Title;

                // Rengi seç
                Color mevcutRenk = ColorTranslator.FromHtml(duzenlenecekGorev.Color);
                foreach (Control ctrl in pnlColorPicker.Controls)
                {
                    if (ctrl is Panel p && p.BackColor == mevcutRenk)
                    {
                        if (secilenRenkPanel != null)
                            secilenRenkPanel.BorderStyle = BorderStyle.None;
                        p.BorderStyle = BorderStyle.FixedSingle;
                        secilenRenkPanel = p;
                        secilenRenk = mevcutRenk;
                    }
                }

                // Günleri seç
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
            this.Text = "Aylık Görev Ekle";
            this.Size = new Size(500, 620);
            this.MinimumSize = new Size(500, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ── BAŞLIK ──────────────────────────────
            Label lblHeader = new Label();
            lblHeader.Text = "Yeni Aylık Görev";
            lblHeader.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblHeader.ForeColor = clrAccent;
            lblHeader.Location = new Point(20, 20);
            lblHeader.AutoSize = true;
            this.Controls.Add(lblHeader);

            // ── GÖREV TANIMI ─────────────────────────
            Label lblTitle = new Label();
            lblTitle.Text = "Görev Tanımı";
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitle.Location = new Point(20, 65);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.Location = new Point(20, 85);
            txtTitle.Size = new Size(445, 30);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.BackColor = clrInput;
            this.Controls.Add(txtTitle);

            // ── RENK SEÇİMİ ──────────────────────────
            Label lblRenk = new Label();
            lblRenk.Text = "Renk Seç";
            lblRenk.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblRenk.Location = new Point(20, 130);
            lblRenk.AutoSize = true;
            this.Controls.Add(lblRenk);

            pnlColorPicker = new Panel();
            pnlColorPicker.Location = new Point(20, 150);
            pnlColorPicker.Size = new Size(445, 45);
            pnlColorPicker.BackColor = clrBackground;
            this.Controls.Add(pnlColorPicker);

            // Renk kutucukları
            for (int i = 0; i < renkler.Length; i++)
            {
                Panel renkKutu = new Panel();
                renkKutu.Size = new Size(35, 35);
                renkKutu.Location = new Point(i * 45, 5);
                renkKutu.BackColor = renkler[i];
                renkKutu.Cursor = Cursors.Hand;
                renkKutu.Tag = renkler[i];

                // İlk renk varsayılan seçili
                if (i == 0)
                {
                    renkKutu.BorderStyle = BorderStyle.FixedSingle;
                    secilenRenkPanel = renkKutu;
                }

                renkKutu.Click += RenkKutu_Click;
                pnlColorPicker.Controls.Add(renkKutu);
            }

            // ── TAKVİM — GÜN SEÇİMİ ──────────────────
            Label lblTakvim = new Label();
            lblTakvim.Text = "Günleri Seç (birden fazla seçebilirsin)";
            lblTakvim.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTakvim.Location = new Point(20, 210);
            lblTakvim.AutoSize = true;
            this.Controls.Add(lblTakvim);

            pnlCalendar = new Panel();
            pnlCalendar.Location = new Point(20, 232);
            pnlCalendar.Size = new Size(445, 270);
            pnlCalendar.BackColor = clrBackground;
            this.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── BUTONLAR ─────────────────────────────
            btnCancel = new Button();
            btnCancel.Text = "İptal";
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.Size = new Size(110, 38);
            btnCancel.Location = new Point(20, 530);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = Color.FromArgb(220, 220, 235);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            btnSave = new Button();
            btnSave.Text = "Kaydet";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(110, 38);
            btnSave.Location = new Point(355, 530);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrAccent;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            this.ResumeLayout();
        }

        private void BuildCalendar()
        {
            pnlCalendar.Controls.Clear();

            DateTime bugun = DateTime.Today;
            DateTime ayinIlkGunu = new DateTime(bugun.Year, bugun.Month, 1);
            int ayinGunSayisi = DateTime.DaysInMonth(bugun.Year, bugun.Month);

            int ilkGunIndex = (int)ayinIlkGunu.DayOfWeek;
            ilkGunIndex = ilkGunIndex == 0 ? 6 : ilkGunIndex - 1;

            string[] gunBasliklari = { "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz" };
            int kareBoyutu = 56;

            // Gün başlıkları
            for (int i = 0; i < 7; i++)
            {
                Label lbl = new Label();
                lbl.Text = gunBasliklari[i];
                lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lbl.ForeColor = clrSubText;
                lbl.Size = new Size(kareBoyutu, 20);
                lbl.Location = new Point(i * kareBoyutu, 0);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                pnlCalendar.Controls.Add(lbl);
            }

            // Günler
            for (int gun = 1; gun <= ayinGunSayisi; gun++)
            {
                int toplamIndex = ilkGunIndex + gun - 1;
                int satir = toplamIndex / 7;
                int sutun = toplamIndex % 7;
                bool bugunMu = gun == bugun.Day;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu - 4, kareBoyutu - 4);
                gunKare.Location = new Point(sutun * kareBoyutu + 2, 25 + satir * kareBoyutu);
                gunKare.BackColor = bugunMu ? clrAccent : clrInput;
                gunKare.Cursor = Cursors.Hand;
                gunKare.Tag = gun;

                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.Font = new Font("Segoe UI", 9,
                    bugunMu ? FontStyle.Bold : FontStyle.Regular);
                lblGunNo.ForeColor = bugunMu ? Color.White : clrText;
                lblGunNo.Size = gunKare.Size;
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                gunKare.Controls.Add(lblGunNo);

                gunKare.Click += GunKare_Click;
                lblGunNo.Click += GunKare_Click;

                pnlCalendar.Controls.Add(gunKare);
            }
        }

        private void RenkKutu_Click(object sender, EventArgs e)
        {
            Panel tiklaanan = sender as Panel;
            if (tiklaanan == null) return;

            // Önceki seçimi kaldır
            if (secilenRenkPanel != null)
                secilenRenkPanel.BorderStyle = BorderStyle.None;

            // Yeni seçim
            tiklaanan.BorderStyle = BorderStyle.FixedSingle;
            secilenRenkPanel = tiklaanan;
            secilenRenk = (Color)tiklaanan.Tag;
        }

        private void GunKare_Click(object sender, EventArgs e)
        {
            Panel gunKare = sender is Label
                ? ((Label)sender).Parent as Panel
                : sender as Panel;

            if (gunKare == null) return;

            int gun = (int)gunKare.Tag;

            if (secilenGunler.Contains(gun))
            {
                // Seçimi kaldır
                secilenGunler.Remove(gun);
                DateTime bugun = DateTime.Today;
                gunKare.BackColor = gun == bugun.Day ? clrAccent : clrInput;
                foreach (Control ctrl in gunKare.Controls)
                    if (ctrl is Label lbl)
                        lbl.ForeColor = gun == bugun.Day ? Color.White : clrText;
            }
            else
            {
                // Seç
                secilenGunler.Add(gun);
                gunKare.BackColor = secilenRenk;
                foreach (Control ctrl in gunKare.Controls)
                    if (ctrl is Label lbl)
                        lbl.ForeColor = Color.White;
            }
        }

        //private void BtnSave_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(txtTitle.Text))
        //    {
        //        MessageBox.Show("Lütfen görev tanımı girin.", "Uyarı",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    if (secilenGunler.Count == 0)
        //    {
        //        MessageBox.Show("Lütfen en az bir gün seçin.", "Uyarı",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    MonthlyTaskItem task = new MonthlyTaskItem();
        //    task.Title = txtTitle.Text.Trim();
        //    task.Color = ColorTranslator.ToHtml(secilenRenk);
        //    task.Days = secilenGunler;
        //    task.YearMonth = yearMonth;

        //    MonthlyTaskService.AddMonthlyTask(task);

        //    this.DialogResult = DialogResult.OK;
        //    this.Close();
        //}

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen görev tanımı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (secilenGunler.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir gün seçin.", "Uyarı",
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
                // Düzenleme modu
                task.Id = duzenlenecekGorev.Id;
                MonthlyTaskService.UpdateMonthlyTask(task);
            }
            else
            {
                // Yeni ekleme modu
                MonthlyTaskService.AddMonthlyTask(task);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ApplyTheme()
        {
            this.BackColor = clrBackground;
            foreach (Control ctrl in this.Controls)
            {
                ctrl.ForeColor = clrText;
                if (ctrl is Label) ctrl.BackColor = clrBackground;
            }
        }
    }
}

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
using yApp.Helpers;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    public partial class MonthlyTaskForm : Form
    {

        private TextBox txtTitle;
        private Panel pnlColorPicker;
        private Panel pnlCalendar;
        private RoundedButton btnSave;

        private Color secilenRenk = Color.FromArgb(99, 102, 241);
        private CalendarPanel takvim;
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
                // Eski seçili daire yalnızca Tag'i sıfırlanıp yeniden
                // çizdirilmiyordu: üzerindeki tik duruyor, iki renk birden
                // seçili görünüyordu.
                foreach (Control ctrl in pnlColorPicker.Controls)
                {
                    Panel p = ctrl as Panel;
                    if (p == null || p.BackColor != mevcutRenk) continue;

                    if (secilenRenkPanel != null && secilenRenkPanel != p)
                    {
                        secilenRenkPanel.Tag = false;
                        secilenRenkPanel.Invalidate();
                    }

                    p.Tag = true;
                    secilenRenkPanel = p;
                    secilenRenk = mevcutRenk;
                    p.Invalidate();
                    break;
                }

                takvim.SelectedDays.Clear();
                takvim.SelectedDays.AddRange(duzenlenecekGorev.Days);
                takvim.SelectedBackColor = secilenRenk;
                takvim.Build();
            }
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Monthly Plans";
            FormOlcusu.Uygula(this, 440, 640);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            // ── HEADER ŞERİDİ ────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(60);
            headerPanel.BackColor = Theme.MonthlyHeader;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Monthly Plans";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(80, 15));
            headerPanel.Controls.Add(lblHeader);

            // ── GÖREV TANIMI ─────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TASK DESCRIPTION";
            lblTitleSmall.Font = Yazi.Etiket;
            lblTitleSmall.ForeColor = Theme.MonthlySubText;
            lblTitleSmall.Location = Olcek.P(new Point(25, 80));
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = Yazi.Giris;
            txtTitle.Location = Olcek.P(new Point(25, 98));
            // Kutu 445px'ti: formun iç alanı 440 olduğu için sağdan 30px
            // kesiliyordu. Altındaki inputCizgi 390px — yazının niyeti
            // buydu, kutu da ona hizalandı.
            txtTitle.Size = Olcek.P(new Size(390, 28));
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Background;
            txtTitle.ForeColor = Theme.MonthlyInk;
            this.Controls.Add(txtTitle);

            // Input altı çizgi
            Panel inputCizgi = new Panel();
            inputCizgi.Location = Olcek.P(new Point(25, 128));
            inputCizgi.Size = Olcek.P(new Size(390, 1));
            inputCizgi.BackColor = Theme.MonthlyHeader;
            this.Controls.Add(inputCizgi);

            // ── RENK SEÇİMİ ──────────────────────────
            Label lblRenk = new Label();
            lblRenk.Text = "SELECT COLOR";
            lblRenk.Font = Yazi.Etiket;
            lblRenk.ForeColor = Theme.MonthlySubText;
            lblRenk.Location = Olcek.P(new Point(25, 148));
            lblRenk.AutoSize = true;
            this.Controls.Add(lblRenk);

            pnlColorPicker = new Panel();
            pnlColorPicker.Location = Olcek.P(new Point(25, 165));
            pnlColorPicker.Size = Olcek.P(new Size(400, 40));
            pnlColorPicker.BackColor = Theme.Background;
            this.Controls.Add(pnlColorPicker);

            for (int i = 0; i < renkler.Length; i++)
            {
                int idx = i;
                Panel daire = new Panel();
                daire.Size = Olcek.P(new Size(36, 36));
                daire.Location = new Point(i * Olcek.P(48), Olcek.P(4));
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
                                Olcek.P(new Point(8, 18)),
                                Olcek.P(new Point(14, 24)),
                                Olcek.P(new Point(26, 11))
                            });
                        }
                    }
                };

                // Önce dikdörtgen bir Region atanıp hemen ardından daire
                // ile eziliyordu; ilki hiç görünmüyordu.
                using (GraphicsPath dairePath = new GraphicsPath())
                {
                    dairePath.AddEllipse(0, 0, Olcek.P(35), Olcek.P(35));
                    daire.Region = new Region(dairePath);
                }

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

                    // Seçili günler yeni rengi hemen göstersin
                    if (takvim != null)
                    {
                        takvim.SelectedBackColor = secilenRenk;
                        takvim.Build();
                    }
                };

                if (i == 0)
                    secilenRenkPanel = daire;

                pnlColorPicker.Controls.Add(daire);
            }

            // ── TAKVİM ───────────────────────────────
            Label lblTakvim = new Label();
            lblTakvim.Text = "SELECT DAYS";
            lblTakvim.Font = Yazi.Etiket;
            lblTakvim.ForeColor = Theme.MonthlySubText;
            lblTakvim.Location = Olcek.P(new Point(25, 225));
            lblTakvim.AutoSize = true;
            this.Controls.Add(lblTakvim);

            pnlCalendar = new Panel();
            pnlCalendar.Location = Olcek.P(new Point(30, 242));
            // 445px iç alanın (440) dışına taşıyordu. İçindeki takvim
            // 15 + 7*46 = 337px yer istiyor; 380 hem ona bol bol yetiyor
            // hem de soldaki 30px boşluğu sağda da bırakıyor.
            pnlCalendar.Size = Olcek.P(new Size(380, 290));
            pnlCalendar.BackColor = Theme.Background;
            this.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── VAZGEÇ BUTONU ─────────────────────────
            Button btnVazgec = new Button();
            btnVazgec.Text = "Cancel";
            btnVazgec.Font = Yazi.Govde;
            btnVazgec.Size = Olcek.P(new Size(100, 38));
            btnVazgec.Location = Olcek.P(new Point(20, 540));
            btnVazgec.FlatStyle = FlatStyle.Flat;
            btnVazgec.FlatAppearance.BorderSize = 0;
            btnVazgec.FlatAppearance.MouseOverBackColor = Theme.CardHover;
            btnVazgec.BackColor = Theme.Background;
            btnVazgec.ForeColor = Theme.MonthlySubText;
            btnVazgec.Cursor = Cursors.Hand;
            btnVazgec.Click += (s, e) => this.Close();
            this.Controls.Add(btnVazgec);

            // Vazgeç altı çizgi
            Panel vazgecCizgi = new Panel();
            vazgecCizgi.Location = Olcek.P(new Point(25, 580));
            vazgecCizgi.Size = Olcek.P(new Size(85, 2));
            vazgecCizgi.BackColor = Theme.MonthlySubText;
            this.Controls.Add(vazgecCizgi);

            // ── KAYDET BUTONU ─────────────────────────
            btnSave = new RoundedButton();
            btnSave.Text = "Save";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(130, 42));
            btnSave.Location = Olcek.P(new Point(280, 540));
            btnSave.CornerRadius = Olcek.P(20);
            btnSave.BackColor = Theme.MonthlyHeader;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnVazgec;

            this.ResumeLayout();
        }

        private void BuildCalendar()
        {
            // Temizlemek atmak demek: Controls.Clear() tek başına
            // eski takvimi ve ay düğmelerini listeden çıkarır ama
            // bırakmaz, pencere tanıtıcıları birikir. Burası yeniden kurulumda
            // her çağrıldığı için yeni bir CalendarPanel kuruluyor.
            Kirpma.Temizle(pnlCalendar);

            int yil = int.Parse(yearMonth.Split('-')[0]);
            int ay = int.Parse(yearMonth.Split('-')[1]);
            int kareBoyutu = Olcek.P(46);

            takvim = new CalendarPanel();
            takvim.Location = Olcek.P(new Point(15, 0));
            takvim.BackColor = Theme.Background;
            takvim.Month = new DateTime(yil, ay, 1);
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = Olcek.P(4);
            takvim.DayGridTop = Olcek.P(25);
            takvim.DayHeaders = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            takvim.HeaderHeight = Olcek.P(20);
            takvim.HeaderFont = Yazi.Etiket;
            takvim.HeaderForeColor = Theme.MonthlyHeader;
            takvim.DayFont = Yazi.Kucuk;
            takvim.DayBackColor = Theme.MonthlyDay;
            takvim.DayForeColor = Theme.MonthlyInk;
            takvim.TodayBackColor = Theme.MonthlyHeader;
            takvim.SelectedBackColor = secilenRenk;
            takvim.SelectionMode = CalendarSelection.Multiple;
            takvim.Build();
            takvim.Size = new Size(7 * kareBoyutu,
                takvim.DayGridTop + takvim.RowCount * kareBoyutu);
            pnlCalendar.Controls.Add(takvim);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task description.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (takvim.SelectedDays.Count == 0)
            {
                MessageBox.Show("Please select at least one day.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MonthlyTaskItem task = new MonthlyTaskItem();
            task.Title = txtTitle.Text.Trim();
            task.Color = ColorTranslator.ToHtml(secilenRenk);
            task.Days = new List<int>(takvim.SelectedDays);
            task.YearMonth = yearMonth;

            bool kaydedildi;
            if (duzenlenecekGorev != null)
            {
                task.Id = duzenlenecekGorev.Id;
                kaydedildi = DatabaseUi.Try(this, "The plan could not be saved.",
                    () => MonthlyTaskService.UpdateMonthlyTask(task));
            }
            else
            {
                kaydedildi = DatabaseUi.Try(this, "The plan could not be saved.",
                    () => MonthlyTaskService.AddMonthlyTask(task));
            }

            if (!kaydedildi) return;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class AddTaskForm : Form
    {

        private TextBox txtTitle;
        private TextBox txtDescription;
        private CheckBox chkIsRecurring;
        private CheckedListBox clbRecurringDays;
        private Label lblRecurringDays;
        private Panel pnlCalendar;
        //private Panel pnlRecurring;
        private Label lblSecilenGun;
        private Label lblTakvim;
        private CheckBox chkBitis;
        private DateTimePicker dtpBitis;
        private RoundedButton btnSave;
        private Label lblHeader;

        private DateTime secilenTarih = DateTime.Today;

        // null ise yeni görev ekleniyor demektir.
        private yappItem duzenlenecek;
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

        // Var olan görevi düzenlemek için. Alanlar görevden doldurulur,
        // kaydet yeni kayıt yazmak yerine güncelleme yapar.
        // yappItem internal olduğu için yapıcı da internal.
        internal AddTaskForm(yappItem gorev) : this()
        {
            duzenlenecek = gorev;

            this.Text = "Edit Task";
            lblHeader.Text = "Edit Task";
            btnSave.Text = "Save";

            txtTitle.Text = gorev.Title;
            txtDescription.Text = gorev.Description ?? "";

            if (gorev.IsRecurring)
            {
                // Tekrarlayan görevde takvim başlangıç gününü gösterir.
                secilenTarih = gorev.StartDate ?? DateTime.Today;

                // Gün listesini görünür yapar.
                chkIsRecurring.Checked = true;

                foreach (string gun in (gorev.RecurringPattern ?? "").Split(','))
                {
                    // 0. sıra "Every Day"; o kendiliğinden işaretleniyor.
                    int sira = clbRecurringDays.Items.IndexOf(gun.Trim());
                    if (sira > 0) clbRecurringDays.SetItemChecked(sira, true);
                }

                if (gorev.EndDate.HasValue)
                {
                    chkBitis.Checked = true;
                    dtpBitis.Value = gorev.EndDate.Value;
                }
            }
            else
            {
                secilenTarih = gorev.DueDate ?? DateTime.Today;
            }

            BuildCalendar();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Task";
            this.Size = new Size(560, 650);
            this.MinimumSize = new Size(560, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = Theme.Header;
            this.Controls.Add(headerPanel);

            lblHeader = new Label();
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
            solPanel.BackColor = Theme.Background;
            this.Controls.Add(solPanel);

            // Görev adı
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "TASK NAME";
            lblTitleSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTitleSmall.ForeColor = Theme.SubText;
            lblTitleSmall.Location = new Point(20, 15);
            lblTitleSmall.AutoSize = true;
            solPanel.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.Location = new Point(20, 33);
            txtTitle.Size = new Size(240, 24);
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Background;
            txtTitle.ForeColor = Theme.Text;
            solPanel.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = new Point(20, 58);
            titleCizgi.Size = new Size(240, 1);
            titleCizgi.BackColor = Theme.Accent;
            solPanel.Controls.Add(titleCizgi);

            // Açıklama
            Label lblDescSmall = new Label();
            lblDescSmall.Text = "DESCRIPTION";
            lblDescSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblDescSmall.ForeColor = Theme.SubText;
            lblDescSmall.Location = new Point(20, 75);
            lblDescSmall.AutoSize = true;
            solPanel.Controls.Add(lblDescSmall);

            txtDescription = new TextBox();
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Location = new Point(20, 93);
            txtDescription.Size = new Size(240, 60);
            txtDescription.Multiline = true;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.BackColor = Theme.Background;
            txtDescription.ForeColor = Theme.Text;
            solPanel.Controls.Add(txtDescription);

            Panel descCizgi = new Panel();
            descCizgi.Location = new Point(20, 155);
            descCizgi.Size = new Size(240, 1);
            descCizgi.BackColor = Theme.Border;
            solPanel.Controls.Add(descCizgi);

            // Tekrarlayan görev checkbox
            chkIsRecurring = new CheckBox();
            chkIsRecurring.Text = "Recurring Task";
            chkIsRecurring.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            chkIsRecurring.ForeColor = Theme.Text;
            chkIsRecurring.BackColor = Theme.Background;
            chkIsRecurring.Location = new Point(20, 175);
            chkIsRecurring.Size = new Size(150, 24);
            chkIsRecurring.CheckedChanged += ChkIsRecurring_CheckedChanged;
            solPanel.Controls.Add(chkIsRecurring);

            // Tekrarlayan günler — sol panelin altında
            lblRecurringDays = new Label();
            lblRecurringDays.Text = "SELECT DAYS";
            lblRecurringDays.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblRecurringDays.ForeColor = Theme.SubText;
            lblRecurringDays.Location = new Point(20, 210);
            lblRecurringDays.AutoSize = true;
            lblRecurringDays.Visible = false;
            solPanel.Controls.Add(lblRecurringDays);

            clbRecurringDays = new CheckedListBox();
            clbRecurringDays.Font = new Font("Segoe UI", 9);
            clbRecurringDays.Location = new Point(20, 228);
            clbRecurringDays.Size = new Size(240, 200);
            clbRecurringDays.BorderStyle = BorderStyle.None;
            clbRecurringDays.BackColor = Theme.Background;
            clbRecurringDays.ForeColor = Theme.Text;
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
            sagPanel.BackColor = Theme.Background;
            this.Controls.Add(sagPanel);

            // Seçilen gün göstergesi
            lblTakvim = new Label();
            lblTakvim.Text = "SELECT DATE";
            lblTakvim.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblTakvim.ForeColor = Theme.SubText;
            lblTakvim.Location = new Point(5, 15);
            lblTakvim.AutoSize = true;
            sagPanel.Controls.Add(lblTakvim);

            lblSecilenGun = new Label();
            lblSecilenGun.Text = DateTime.Today.ToString("dd MMM yyyy",
                new CultureInfo("en-US"));
            lblSecilenGun.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSecilenGun.ForeColor = Theme.Header;
            lblSecilenGun.Location = new Point(5, 30);
            lblSecilenGun.AutoSize = true;
            sagPanel.Controls.Add(lblSecilenGun);

            // Takvim paneli
            pnlCalendar = new Panel();
            pnlCalendar.Location = new Point(0, 55);
            pnlCalendar.Size = new Size(275, 250);
            pnlCalendar.BackColor = Theme.Background;
            sagPanel.Controls.Add(pnlCalendar);

            BuildCalendar();

            // ── BİTİŞ GÜNÜ (yalnızca tekrarlayan görevde) ──
            // Takvimde seçilen gün tekrarlayan görevde başlangıç sayılıyor.
            // Bitiş isteğe bağlı; boş bırakılırsa görev süresiz tekrarlar.
            chkBitis = new CheckBox();
            chkBitis.Text = "Ends on";
            chkBitis.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            chkBitis.ForeColor = Theme.Text;
            chkBitis.BackColor = Theme.Background;
            chkBitis.Location = new Point(5, 325);
            chkBitis.Size = new Size(85, 24);
            chkBitis.Visible = false;
            chkBitis.CheckedChanged += (s, e) => dtpBitis.Enabled = chkBitis.Checked;
            sagPanel.Controls.Add(chkBitis);

            dtpBitis = new DateTimePicker();
            dtpBitis.Font = new Font("Segoe UI", 9);
            // Short biçim sistem yereline göre yazıyor; arayüzün geri kalanı
            // İngilizce olduğu için yerelden bağımsız bir biçim kullanılıyor.
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.CustomFormat = "dd.MM.yyyy";
            dtpBitis.Location = new Point(95, 325);
            dtpBitis.Size = new Size(170, 24);
            dtpBitis.Value = DateTime.Today.AddMonths(3);
            dtpBitis.Enabled = false;
            dtpBitis.Visible = false;
            sagPanel.Controls.Add(dtpBitis);

            // ── AYIRICI ──────────────────────────────
            Panel ayirici = new Panel();
            ayirici.Location = new Point(272, 55);
            ayirici.Size = new Size(1, 510);
            ayirici.BackColor = Theme.Border;
            this.Controls.Add(ayirici);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = new Point(0, 565);
            altPanel.Size = new Size(560, 55);
            altPanel.BackColor = Theme.Card;
            this.Controls.Add(altPanel);

            // Cancel butonu
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.Size = new Size(90, 32);
            btnCancel.Location = new Point(15, 11);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Theme.Card;
            btnCancel.ForeColor = Theme.SubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            // Add Task butonu
            btnSave = new RoundedButton();
            btnSave.Text = "Add Task";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(120, 36);
            btnSave.Location = new Point(425, 9);
            btnSave.BackColor = Theme.Header;
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.ResumeLayout();
        }

        private void BuildCalendar()
        {
            pnlCalendar.Controls.Clear();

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
            btnOncekiAy.BackColor = Theme.Background;
            btnOncekiAy.ForeColor = Theme.Accent;
            btnOncekiAy.Cursor = Cursors.Hand;
            btnOncekiAy.Click += (s, e) => AyDegistir(-1);
            pnlCalendar.Controls.Add(btnOncekiAy);

            // Ay başlığı
            Label lblAy = new Label();
            lblAy.Text = secilenTarih.ToString("MMM yyyy",
                new CultureInfo("en-US")).ToUpper();
            lblAy.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            lblAy.ForeColor = Theme.Text;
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
            btnSonrakiAy.BackColor = Theme.Background;
            btnSonrakiAy.ForeColor = Theme.Accent;
            btnSonrakiAy.Cursor = Cursors.Hand;
            btnSonrakiAy.Click += (s, e) => AyDegistir(1);
            pnlCalendar.Controls.Add(btnSonrakiAy);

            // Gün ızgarası
            CalendarPanel takvim = new CalendarPanel();
            takvim.Location = new Point(baslangicX, 28);
            takvim.BackColor = Theme.Background;
            takvim.Month = secilenTarih;
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = 3;
            takvim.DayGridTop = 20;
            takvim.DayHeaders = new[] { "Mo", "Tu", "We", "Th", "Fr", "Sa", "Su" };
            takvim.HeaderHeight = 18;
            takvim.HeaderFont = new Font("Segoe UI", 7, FontStyle.Bold);
            takvim.HeaderForeColor = Theme.SubText;
            takvim.DayFont = new Font("Segoe UI", 8);
            takvim.DayBackColor = Theme.CalendarDay;
            takvim.DayForeColor = Theme.Text;
            takvim.TodayBackColor = Theme.Accent;
            takvim.SelectedBackColor = Theme.Header;
            takvim.SelectionMode = CalendarSelection.Single;
            takvim.SelectedDays.Add(secilenTarih.Day);
            takvim.SelectionChanged += Takvim_SelectionChanged;
            takvim.Build();
            takvim.Size = new Size(7 * kareBoyutu,
                takvim.DayGridTop + takvim.RowCount * kareBoyutu);
            pnlCalendar.Controls.Add(takvim);

            // Panel yüksekliğini dinamik ayarla
            pnlCalendar.Height = 28 + takvim.Height + 10;

            // Ay değiştirildiğinde etiket takvimle aynı tarihi göstermeli.
            SecilenGunuYaz();
        }

        private void AyDegistir(int fark)
        {
            secilenTarih = new DateTime(
                secilenTarih.Year, secilenTarih.Month, 1).AddMonths(fark);
            BuildCalendar();
        }

        private void Takvim_SelectionChanged(object sender, EventArgs e)
        {
            CalendarPanel takvim = (CalendarPanel)sender;
            if (takvim.SelectedDays.Count == 0) return;

            secilenTarih = new DateTime(secilenTarih.Year,
                secilenTarih.Month, takvim.SelectedDays[0]);
            SecilenGunuYaz();
        }

        private void SecilenGunuYaz()
        {
            if (lblSecilenGun != null)
                lblSecilenGun.Text = secilenTarih.ToString(
                    "dd MMM yyyy", new CultureInfo("en-US"));
        }

        private void ChkIsRecurring_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkIsRecurring.Checked;
            lblRecurringDays.Visible = isChecked;
            clbRecurringDays.Visible = isChecked;

            // Takvimdeki gün tekrarlayan görevde başlangıç günü oluyor.
            lblTakvim.Text = isChecked ? "STARTS ON" : "SELECT DATE";
            chkBitis.Visible = isChecked;
            dtpBitis.Visible = isChecked;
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

            if (chkIsRecurring.Checked && chkBitis.Checked
                && dtpBitis.Value.Date < secilenTarih)
            {
                MessageBox.Show("The end date cannot be before the start date.",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<yappItem> eklenecekler = new List<yappItem>();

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

                // Tekrarlayan görev tek satır; günler virgülle ayrılıyor.
                // Önceden her gün için ayrı kayıt yazılıyordu: "Every Day"
                // yedi görev üretiyor, birini silmek diğer altısını bırakıyordu.
                yappItem task = new yappItem();
                task.Title = txtTitle.Text.Trim();
                task.Description = txtDescription.Text.Trim();
                task.IsRecurring = true;
                task.RecurringPattern = string.Join(",", gunler);
                task.CreatedDate = DateTime.Now;
                task.DueDate = null;   // hafta gününe bağlı, tek bir günü yok
                task.StartDate = secilenTarih;
                task.EndDate = chkBitis.Checked
                    ? (DateTime?)dtpBitis.Value.Date
                    : null;
                eklenecekler.Add(task);
            }
            else
            {
                yappItem task = new yappItem();
                task.Title = txtTitle.Text.Trim();
                task.Description = txtDescription.Text.Trim();
                task.IsRecurring = false;
                task.RecurringPattern = "";
                task.CreatedDate = DateTime.Now;
                task.DueDate = secilenTarih;
                eklenecekler.Add(task);
            }

            // Kayıt başarısızsa form açık kalsın, yazılanlar kaybolmasın.
            bool kaydedildi;
            if (duzenlenecek != null)
            {
                yappItem guncel = eklenecekler[0];
                guncel.Id = duzenlenecek.Id;
                kaydedildi = DatabaseUi.Try(this, "The task could not be saved.",
                    () => TaskService.UpdateTask(guncel));
            }
            else
            {
                kaydedildi = DatabaseUi.Try(this, "The task could not be saved.",
                    () => TaskService.AddTasks(eklenecekler));
            }

            if (!kaydedildi) return;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
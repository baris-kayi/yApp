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
    public partial class AddTaskForm : Form
    {
        public AddTaskForm()
        {
            InitializeComponent();

            BuildUI();
            ApplyTheme();
        }

        private Color clrBackground = Color.White;
        private Color clrAccent = Color.FromArgb(99, 102, 241);
        private Color clrText = Color.FromArgb(20, 20, 30);
        private Color clrInput = Color.FromArgb(245, 245, 250);
        private Color clrBorder = Color.FromArgb(220, 220, 235);



        // Kontroller
        private TextBox txtTitle;
        private TextBox txtDescription;
        private ComboBox cmbTaskType;
        private DateTimePicker dtpDueDate;
        private CheckBox chkHasDueDate;
        private CheckBox chkIsRecurring;
        //private ComboBox cmbRecurringPattern;
        private CheckedListBox clbRecurringDays;
        private Label lblRecurringPattern;
        private Button btnSave;
        private Button btnCancel;


        private void BuildUI()
        {
            this.SuspendLayout();
            this.Padding = new Padding(20);

            // ── BAŞLIK ──────────────────────────────
            Label lblHeader = new Label();
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "Yeni Görev Ekle";
            lblHeader.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblHeader.Location = new Point(20, 20);
            lblHeader.Size = new Size(420, 30);
            this.Controls.Add(lblHeader);

            // ── GÖREV ADI ────────────────────────────
            Label lblTitle = new Label();
            lblTitle.Text = "Görev Adı";
            lblTitle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblTitle.Location = new Point(20, 70);
            lblTitle.Size = new Size(420, 20);
            this.Controls.Add(lblTitle);

            txtTitle = new TextBox();
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.Location = new Point(20, 93);
            txtTitle.Size = new Size(420, 30);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtTitle);

            // ── AÇIKLAMA ─────────────────────────────
            Label lblDesc = new Label();
            lblDesc.Text = "Açıklama (opsiyonel)";
            lblDesc.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDesc.Location = new Point(20, 135);
            lblDesc.Size = new Size(420, 20);
            this.Controls.Add(lblDesc);

            txtDescription = new TextBox();
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.Location = new Point(20, 158);
            txtDescription.Size = new Size(420, 70);
            txtDescription.Multiline = true;
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtDescription);

            // ── GÖREV TÜRÜ ───────────────────────────
            Label lblType = new Label();
            lblType.Text = "Görev Türü";
            lblType.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblType.Location = new Point(20, 245);
            lblType.Size = new Size(420, 20);
            this.Controls.Add(lblType);

            cmbTaskType = new ComboBox();
            cmbTaskType.Font = new Font("Segoe UI", 10);
            cmbTaskType.Location = new Point(20, 268);
            cmbTaskType.Size = new Size(200, 30);
            cmbTaskType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaskType.Items.AddRange(new object[] { "Daily", "Weekly", "Monthly" });
            cmbTaskType.SelectedIndex = 0;
            this.Controls.Add(cmbTaskType);

            // ── SON TARİH ────────────────────────────
            chkHasDueDate = new CheckBox();
            chkHasDueDate.Text = "Son tarih belirle";
            chkHasDueDate.Font = new Font("Segoe UI", 9);
            chkHasDueDate.Location = new Point(20, 315);
            chkHasDueDate.Size = new Size(200, 24);
            chkHasDueDate.CheckedChanged += ChkHasDueDate_CheckedChanged;
            this.Controls.Add(chkHasDueDate);

            dtpDueDate = new DateTimePicker();
            dtpDueDate.Font = new Font("Segoe UI", 10);
            dtpDueDate.Location = new Point(20, 342);
            dtpDueDate.Size = new Size(200, 30);
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Enabled = false;
            this.Controls.Add(dtpDueDate);

            // ── TEKRARLAYAN GÖREV ────────────────────
            chkIsRecurring = new CheckBox();
            chkIsRecurring.Text = "Tekrarlayan Görev";
            chkIsRecurring.Font = new Font("Segoe UI", 9);
            chkIsRecurring.Location = new Point(240, 270);
            chkIsRecurring.Size = new Size(200, 24);
            chkIsRecurring.CheckedChanged += ChkIsRecurring_CheckedChanged;
            this.Controls.Add(chkIsRecurring);

            
            lblRecurringPattern = new Label();
            lblRecurringPattern.Text = "Tekrar Günleri";
            lblRecurringPattern.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblRecurringPattern.Location = new Point(250, 330); 
            lblRecurringPattern.Size = new Size(200, 20);
            //lblRecurringPattern.Location = new Point(20, 395);
            //lblRecurringPattern.Size = new Size(440, 20);
            lblRecurringPattern.Visible = false;
            this.Controls.Add(lblRecurringPattern);

            clbRecurringDays = new CheckedListBox();
            clbRecurringDays.Font = new Font("Segoe UI", 9);
            clbRecurringDays.Location = new Point(250, 353); // sağ tarafa al
            clbRecurringDays.Size = new Size(200, 150);
            //clbRecurringDays.Location = new Point(20, 418);
            //clbRecurringDays.Size = new Size(440, 130);
            clbRecurringDays.BorderStyle = BorderStyle.FixedSingle;
            clbRecurringDays.CheckOnClick = true;
            clbRecurringDays.Items.AddRange(new object[]
            {
                "Hepsi",
                "Pazartesi", "Salı", "Çarşamba",
                "Perşembe", "Cuma", "Cumartesi", "Pazar"
            });
            clbRecurringDays.Visible = false;
            clbRecurringDays.ItemCheck += ClbRecurringDays_ItemCheck;
            this.Controls.Add(clbRecurringDays);

            // ── KAYDET / İPTAL ───────────────────────
            btnSave = new Button();
            btnSave.Text = "Kaydet";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(120, 40);
            btnSave.Location = new Point(200, 420);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrAccent;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button();
            btnCancel.Text = "İptal";
            btnCancel.Font = new Font("Segoe UI", 10);
            btnCancel.Size = new Size(120, 40);
            btnCancel.Location = new Point(40, 420);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);

            this.ResumeLayout();
        }

        

        private void ApplyTheme()
        {
            this.BackColor = clrBackground;

            foreach (Control ctrl in this.Controls)
            {
                ctrl.ForeColor = clrText;
                ctrl.BackColor = clrBackground;

                if (ctrl is TextBox || ctrl is ComboBox || ctrl is DateTimePicker)
                {
                    ctrl.BackColor = clrInput;
                    ctrl.ForeColor = clrText;
                }

                if (ctrl is Button btn && btn.Name != "btnSave")
                {
                    btn.BackColor = Color.FromArgb(220, 220, 235);
                    btn.FlatAppearance.BorderColor = clrBorder;
                }
            }
        }



        // ── EVENT HANDLER'LAR ─────────────────────────────────────

        private void ChkHasDueDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpDueDate.Enabled = chkHasDueDate.Checked;
        }

        private void ChkIsRecurring_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = chkIsRecurring.Checked;
            lblRecurringPattern.Visible = isChecked;
            clbRecurringDays.Visible = isChecked;
            //cmbRecurringPattern.Visible = isChecked;

            if (isChecked)
            {
                // Tekrarlayan seçilince görev türünü Weekly yap
                cmbTaskType.SelectedItem = "Weekly";
            }
        }

        private void ClbRecurringDays_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // "Hepsi" seçilince tüm günleri işaretle
            if (e.Index == 0)
            {
                bool hepsiniSec = e.NewValue == CheckState.Checked;
                for (int i = 1; i < clbRecurringDays.Items.Count; i++)
                {
                    clbRecurringDays.SetItemChecked(i, hepsiniSec);
                }
            }
            else
            {
                // Bir gün işareti kaldırılınca "Hepsi" seçimini kaldır
                if (e.NewValue == CheckState.Unchecked)
                {
                    clbRecurringDays.SetItemChecked(0, false);
                }

                // Tüm günler seçilince "Hepsi" yi otomatik işaretle
                int seciliSayisi = clbRecurringDays.CheckedItems.Count;
                if (e.NewValue == CheckState.Checked && seciliSayisi == 6)
                {
                    clbRecurringDays.SetItemChecked(0, true);
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen görev adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (chkIsRecurring.Checked && clbRecurringDays.CheckedItems.Count == 0)
            {
                MessageBox.Show("Lütfen en az bir tekrar günü seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Görevi oluştur
            yappItem task = new yappItem();
            task.Title = txtTitle.Text.Trim();
            task.Description = txtDescription.Text.Trim();
            task.TaskType = cmbTaskType.SelectedItem.ToString();
            task.IsRecurring = chkIsRecurring.Checked;

            if (chkIsRecurring.Checked)
            {
                List<string> seciliGunler = new List<string>();
                foreach (var item in clbRecurringDays.CheckedItems)
                {
                    if (item.ToString() != "Hepsi")
                        seciliGunler.Add(item.ToString());
                }
                task.RecurringPattern = string.Join(",", seciliGunler);
            }
            else
            {
                task.RecurringPattern = "";
            }

            task.DueDate = chkHasDueDate.Checked
                ? (DateTime?)dtpDueDate.Value.Date
                : null;
            task.CreatedDate = DateTime.Now;

            // Veritabanına kaydet
            TaskService.AddTask(task);

            MessageBox.Show("Görev başarıyla eklendi!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

}


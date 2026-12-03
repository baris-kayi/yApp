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

    }
}
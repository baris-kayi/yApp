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
    // Kaydet düğmesi: doğrulama, yeni kayıt ya da güncelleme.
    public partial class AddTaskForm : Form
    {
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

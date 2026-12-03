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

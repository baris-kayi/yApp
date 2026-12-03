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
    // Gün seçme takvimi ve ay gezinmesi.
    public partial class AddTaskForm : Form
    {
        private void BuildCalendar()
        {
            // Temizlemek atmak demek: Controls.Clear() tek başına
            // eski takvimi ve ay düğmelerini listeden çıkarır ama
            // bırakmaz, pencere tanıtıcıları birikir. Burası AyDegistir ay gezinmesinde
            // her çağrıldığı için yeni bir CalendarPanel kuruluyor.
            Kirpma.Temizle(pnlCalendar);

            int kareBoyutu = Olcek.P(34);
            int baslangicX = Olcek.P(5);

            // Önceki ay butonu
            Button btnOncekiAy = new Button();
            btnOncekiAy.Text = "‹";
            btnOncekiAy.Font = Yazi.SimgeKucuk;
            btnOncekiAy.Size = Olcek.P(new Size(26, 24));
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
                Kultur.Arayuz).ToUpper();
            lblAy.Font = Yazi.Etiket;
            lblAy.ForeColor = Theme.Text;
            lblAy.Size = Olcek.P(new Size(180, 24));
            lblAy.Location = new Point(baslangicX + Olcek.P(28), Olcek.P(2));
            lblAy.TextAlign = ContentAlignment.MiddleCenter;
            pnlCalendar.Controls.Add(lblAy);

            // Sonraki ay butonu
            Button btnSonrakiAy = new Button();
            btnSonrakiAy.Text = "›";
            btnSonrakiAy.Font = Yazi.SimgeKucuk;
            btnSonrakiAy.Size = Olcek.P(new Size(26, 24));
            btnSonrakiAy.Location = new Point(baslangicX + Olcek.P(210), 0);
            btnSonrakiAy.FlatStyle = FlatStyle.Flat;
            btnSonrakiAy.FlatAppearance.BorderSize = 0;
            btnSonrakiAy.BackColor = Theme.Background;
            btnSonrakiAy.ForeColor = Theme.Accent;
            btnSonrakiAy.Cursor = Cursors.Hand;
            btnSonrakiAy.Click += (s, e) => AyDegistir(1);
            pnlCalendar.Controls.Add(btnSonrakiAy);

            // Gün ızgarası
            CalendarPanel takvim = new CalendarPanel();
            takvim.Location = new Point(baslangicX, Olcek.P(28));
            takvim.BackColor = Theme.Background;
            takvim.Month = secilenTarih;
            takvim.CellSize = kareBoyutu;
            takvim.CellPadding = Olcek.P(3);
            takvim.DayGridTop = Olcek.P(20);
            takvim.DayHeaders = new[] { "Mo", "Tu", "We", "Th", "Fr", "Sa", "Su" };
            takvim.HeaderHeight = Olcek.P(18);
            takvim.HeaderFont = Yazi.Etiket;
            takvim.HeaderForeColor = Theme.SubText;
            takvim.DayFont = Yazi.Mikro;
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
            pnlCalendar.Height = Olcek.P(28) + takvim.Height + Olcek.P(10);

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
                    "dd MMM yyyy", Kultur.Arayuz);
        }
    }
}

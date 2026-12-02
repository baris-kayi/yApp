using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace yApp.Helpers
{
    internal enum CalendarSelection
    {
        None,       // MonthlyView — sadece gosterim
        Single,     // AddTaskForm — tek gun
        Multiple    // MonthlyTaskForm — birden cok gun
    }

    internal class DayCellEventArgs : EventArgs
    {
        public int Day { get; private set; }
        public Panel Cell { get; private set; }

        public DayCellEventArgs(int day, Panel cell)
        {
            Day = day;
            Cell = cell;
        }
    }

    // Ay takvimi ızgarası.
    //
    // Pazartesi-başlangıçlı ilk gün indeksi, satır/sütun yerleşimi ve
    // "bugün" tespiti önceden üç ayrı formda birebir kopyalanmıştı.
    // Ölçüler, renkler ve seçim davranışı dışarıdan verilir; hesap burada.
    internal class CalendarPanel : Panel
    {
        // ── GÖSTERİLEN AY ────────────────────────────────────
        public DateTime Month { get; set; }

        // ── ÖLÇÜLER ──────────────────────────────────────────
        // Hücre adımı. Kare boyutu = CellSize - CellPadding,
        // yatay kaydırma = CellPadding / 2 (eski kodların yaptığı gibi).
        public int CellSize { get; set; }
        public int CellPadding { get; set; }

        // Gün karelerinin, kontrolün üstünden itibaren başladığı Y.
        public int DayGridTop { get; set; }

        // ── GÜN BAŞLIKLARI ───────────────────────────────────
        public bool ShowDayHeaders { get; set; }
        public string[] DayHeaders { get; set; }
        public int HeaderHeight { get; set; }
        public Font HeaderFont { get; set; }
        public Color HeaderForeColor { get; set; }

        // ── GÜN HÜCRELERİ ────────────────────────────────────
        public Font DayFont { get; set; }
        // 0 ise etiket kareyi tümüyle kaplar; değilse üstte sabit
        // yükseklikte durur (MonthlyView altta noktalara yer bırakıyor).
        public int DayLabelHeight { get; set; }

        public Color DayBackColor { get; set; }
        public Color DayForeColor { get; set; }
        public Color TodayBackColor { get; set; }
        public Color TodayForeColor { get; set; }
        public Color SelectedBackColor { get; set; }
        public Color SelectedForeColor { get; set; }

        // ── SEÇİM ────────────────────────────────────────────
        public CalendarSelection SelectionMode { get; set; }
        public List<int> SelectedDays { get; private set; }

        public event EventHandler SelectionChanged;
        public event EventHandler<DayCellEventArgs> DayCellCreated;

        // Build() sonrası kaç satır çizildiği — panel yüksekliğini
        // aya göre ayarlamak isteyen formlar kullanıyor.
        public int RowCount { get; private set; }

        public CalendarPanel()
        {
            Month = DateTime.Today;
            CellSize = Olcek.P(34);
            CellPadding = Olcek.P(3);
            DayGridTop = Olcek.P(20);
            ShowDayHeaders = true;
            DayHeaders = new[] { "Mo", "Tu", "We", "Th", "Fr", "Sa", "Su" };
            HeaderHeight = Olcek.P(18);
            HeaderFont = Yazi.Etiket;
            HeaderForeColor = Theme.SubText;
            DayFont = Yazi.Mikro;
            DayLabelHeight = 0;
            DayBackColor = Theme.CalendarDay;
            DayForeColor = Theme.Text;
            TodayBackColor = Theme.Accent;
            TodayForeColor = Color.White;
            SelectedBackColor = Theme.Header;
            SelectedForeColor = Color.White;
            SelectionMode = CalendarSelection.None;
            SelectedDays = new List<int>();
        }

        // ── IZGARA HESABI ────────────────────────────────────

        // Ayın ilk gününün pazartesi-başlangıçlı sütun indeksi (0..6).
        private int IlkSutun()
        {
            int index = (int)new DateTime(Month.Year, Month.Month, 1).DayOfWeek;
            return index == 0 ? 6 : index - 1;
        }

        private int GunSayisi()
        {
            return DateTime.DaysInMonth(Month.Year, Month.Month);
        }

        private bool BugunMu(int gun)
        {
            DateTime bugun = DateTime.Today;
            return gun == bugun.Day
                && Month.Month == bugun.Month
                && Month.Year == bugun.Year;
        }

        private bool SeciliMi(int gun)
        {
            return SelectionMode != CalendarSelection.None
                && SelectedDays.Contains(gun);
        }

        // ── ÇİZİM ────────────────────────────────────────────

        public void Build()
        {
            // Controls.Clear() kontrolleri listeden çıkarır ama
            // ATMAZ: pencere tanıtıcıları kontroller toplanana
            // kadar duruyor ve tekrar tekrar çizince süreç USER
            // tanıtıcı kotasını aşıyor. MonthlyTaskForm her renk
            // tıklamasında burayı çağırıyor; ölçüldü (2026-12-02):
            // çizim başına ~69 tanıtıcı, 150. çizimde çökme.
            Kirpma.Temizle(this);

            int ilkSutun = IlkSutun();
            int gunSayisi = GunSayisi();
            int kareBoyutu = CellSize - CellPadding;
            int kaydirma = CellPadding / 2;

            RowCount = ((ilkSutun + gunSayisi - 1) / 7) + 1;

            if (ShowDayHeaders)
            {
                for (int i = 0; i < 7; i++)
                {
                    Label lbl = new Label();
                    lbl.Text = DayHeaders[i];
                    lbl.Font = HeaderFont;
                    lbl.ForeColor = HeaderForeColor;
                    lbl.Size = new Size(CellSize, HeaderHeight);
                    lbl.Location = new Point(i * CellSize, 0);
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    Controls.Add(lbl);
                }
            }

            for (int gun = 1; gun <= gunSayisi; gun++)
            {
                int toplamIndex = ilkSutun + gun - 1;
                int satir = toplamIndex / 7;
                int sutun = toplamIndex % 7;

                Panel gunKare = new Panel();
                gunKare.Size = new Size(kareBoyutu, kareBoyutu);
                gunKare.Location = new Point(
                    sutun * CellSize + kaydirma,
                    DayGridTop + satir * CellSize);
                gunKare.Cursor = Cursors.Hand;
                gunKare.Tag = gun;

                Label lblGunNo = new Label();
                lblGunNo.Text = gun.ToString();
                lblGunNo.TextAlign = ContentAlignment.MiddleCenter;
                lblGunNo.Tag = gun;
                if (DayLabelHeight > 0)
                {
                    lblGunNo.Size = new Size(kareBoyutu, DayLabelHeight);
                    lblGunNo.Location = new Point(0, Olcek.P(2));
                }
                else
                {
                    lblGunNo.Size = gunKare.Size;
                }
                gunKare.Controls.Add(lblGunNo);

                HucreyiBoya(gunKare, gun);

                if (SelectionMode != CalendarSelection.None)
                {
                    gunKare.Click += GunKare_Click;
                    lblGunNo.Click += GunKare_Click;
                }

                Controls.Add(gunKare);

                if (DayCellCreated != null)
                    DayCellCreated(this, new DayCellEventArgs(gun, gunKare));
            }
        }

        private void HucreyiBoya(Panel gunKare, int gun)
        {
            bool secili = SeciliMi(gun);
            bool bugun = BugunMu(gun);

            gunKare.BackColor = secili
                ? SelectedBackColor
                : bugun
                    ? TodayBackColor
                    : DayBackColor;

            Color yaziRengi = secili
                ? SelectedForeColor
                : bugun
                    ? TodayForeColor
                    : DayForeColor;

            FontStyle stil = (secili || bugun)
                ? FontStyle.Bold
                : FontStyle.Regular;

            foreach (Control ctrl in gunKare.Controls)
            {
                Label lbl = ctrl as Label;
                if (lbl == null) continue;
                lbl.ForeColor = yaziRengi;
                lbl.Font = HucreFontu(stil);
            }
        }

        // Hücre yazısı iki halden biri: normal ya da kalın. Her hücre için
        // yeni Font üretiliyordu — 42 günlük bir ayda her çizimde 42 GDI
        // tanıtıcısı, hiçbiri bırakılmıyordu. Kalın hal bir kez üretilip
        // saklanıyor, DayFont değişirse yenileniyor.
        private Font kalinGunFontu;

        private Font HucreFontu(FontStyle stil)
        {
            if (stil != FontStyle.Bold) return DayFont;

            if (kalinGunFontu == null
                || kalinGunFontu.Size != DayFont.Size
                || kalinGunFontu.FontFamily.Name != DayFont.FontFamily.Name)
            {
                if (kalinGunFontu != null) kalinGunFontu.Dispose();
                kalinGunFontu = new Font(DayFont, FontStyle.Bold);
            }

            return kalinGunFontu;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && kalinGunFontu != null)
            {
                kalinGunFontu.Dispose();
                kalinGunFontu = null;
            }
            base.Dispose(disposing);
        }

        private void GunKare_Click(object sender, EventArgs e)
        {
            Label etiket = sender as Label;
            Panel gunKare = etiket != null
                ? etiket.Parent as Panel
                : sender as Panel;

            if (gunKare == null || !(gunKare.Tag is int)) return;
            int gun = (int)gunKare.Tag;

            if (SelectionMode == CalendarSelection.Single)
            {
                List<int> eskiler = new List<int>(SelectedDays);
                SelectedDays.Clear();
                SelectedDays.Add(gun);

                // Seçimi bırakan hücreleri eski görünümüne döndür
                foreach (int eski in eskiler)
                {
                    Panel hucre = HucreBul(eski);
                    if (hucre != null) HucreyiBoya(hucre, eski);
                }
            }
            else
            {
                if (SelectedDays.Contains(gun))
                    SelectedDays.Remove(gun);
                else
                    SelectedDays.Add(gun);
            }

            HucreyiBoya(gunKare, gun);

            if (SelectionChanged != null)
                SelectionChanged(this, EventArgs.Empty);
        }

        private Panel HucreBul(int gun)
        {
            foreach (Control ctrl in Controls)
            {
                Panel p = ctrl as Panel;
                if (p != null && p.Tag is int && (int)p.Tag == gun)
                    return p;
            }
            return null;
        }
    }
}

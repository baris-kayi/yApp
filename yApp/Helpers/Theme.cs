using System.Drawing;

namespace yApp.Helpers
{
    // Uygulamanın renk paleti. Önceden her formun başında ayrı ayrı
    // tanımlıydı ve zamanla birbirinden ayrışmıştı (başlık turuncusu üç
    // farklı değere düşmüştü). Renk değiştirmek artık tek yerden yapılır.
    //
    // Buraya yalnızca arayüzün kendi renkleri girer. Aylık planların
    // kullanıcı tarafından seçilen renkleri veri sayılır; onlar
    // MonthlyTaskForm'daki paletten gelir.
    internal static class Theme
    {
        // ── ANA PALET ────────────────────────────────────────
        public static readonly Color Background = Color.FromArgb(235, 240, 233);
        public static readonly Color Header     = Color.FromArgb(254, 112, 2);
        public static readonly Color Accent     = Color.FromArgb(108, 120, 104);
        public static readonly Color Text       = Color.FromArgb(60, 50, 45);
        public static readonly Color SubText    = Color.FromArgb(120, 120, 110);
        public static readonly Color Border     = Color.FromArgb(200, 195, 180);
        public static readonly Color Card       = Color.FromArgb(220, 225, 218);
        public static readonly Color CardHover  = Color.FromArgb(230, 225, 210);

        // ── TAKVİM IZGARASI (CalendarPanel varsayılanı) ──────
        public static readonly Color CalendarDay = Color.FromArgb(215, 222, 213);

        // ── HAFTALIK GÖRÜNÜM (MainForm) ──────────────────────
        public static readonly Color TaskAccent    = Color.FromArgb(59, 130, 246);
        public static readonly Color TaskSubText   = Color.FromArgb(100, 100, 120);
        public static readonly Color TodayColumn   = Color.FromArgb(240, 248, 255);
        public static readonly Color TodayBadge    = Color.FromArgb(30, 41, 59);
        public static readonly Color DayHeader     = Color.FromArgb(148, 163, 184);
        public static readonly Color DayHeaderText = Color.FromArgb(60, 60, 80);
        public static readonly Color DoneCard      = Color.FromArgb(245, 245, 248);
        public static readonly Color DoneAccent    = Color.FromArgb(180, 180, 200);

        // ── AYLIK GÖRÜNÜM (MonthlyView / MonthlyTaskForm) ────
        public static readonly Color MonthlyInk       = Color.FromArgb(72, 83, 68);
        public static readonly Color MonthlySubText   = Color.FromArgb(120, 133, 116);
        public static readonly Color MonthlyBorder    = Color.FromArgb(200, 212, 197);
        public static readonly Color MonthlyHeader    = Color.FromArgb(254, 111, 18);
        public static readonly Color MonthlyCard      = Color.FromArgb(245, 242, 235);
        public static readonly Color MonthlyDay       = Color.FromArgb(232, 228, 218);
        public static readonly Color MonthlyToday     = Color.FromArgb(121, 134, 116);
        public static readonly Color MonthlyNavButton = Color.FromArgb(240, 235, 220);

        // ── HEDEF DEFTERİ (MonthlyView sağ panel) ────────────
        public static readonly Color NotePaper  = Color.FromArgb(255, 252, 240);
        public static readonly Color NoteLine   = Color.FromArgb(180, 170, 140);
        public static readonly Color NoteInk    = Color.FromArgb(20, 20, 30);
        public static readonly Color NoteDone   = Color.FromArgb(150, 150, 150);
        public static readonly Color NoteSubInk = Color.FromArgb(45, 52, 54);

        // ── DURUM RENKLERİ ───────────────────────────────────
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Star   = Color.FromArgb(234, 179, 8);
    }
}

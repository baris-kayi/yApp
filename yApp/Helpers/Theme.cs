using System.Drawing;

namespace yApp.Helpers
{
    // Uygulamanın renk paleti. Önceden her formun başında ayrı ayrı
    // tanımlıydı ve zamanla birbirinden ayrışmıştı (başlık turuncusu üç
    // farklı değere düşmüştü). Renk değiştirmek artık tek yerden yapılır.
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

        // ── HAFTALIK GÖRÜNÜM (MainForm) ──────────────────────
        public static readonly Color TaskAccent  = Color.FromArgb(59, 130, 246);
        public static readonly Color TaskSubText = Color.FromArgb(100, 100, 120);

        // ── AYLIK GÖRÜNÜM (MonthlyView / MonthlyTaskForm) ────
        public static readonly Color MonthlyInk     = Color.FromArgb(72, 83, 68);
        public static readonly Color MonthlySubText = Color.FromArgb(120, 133, 116);
        public static readonly Color MonthlyBorder  = Color.FromArgb(200, 212, 197);
        public static readonly Color MonthlyHeader  = Color.FromArgb(254, 111, 18);

        // ── DURUM RENKLERİ ───────────────────────────────────
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);
        public static readonly Color Star   = Color.FromArgb(234, 179, 8);
    }
}

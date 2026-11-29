using System.Drawing;

namespace yApp.Helpers
{
    // Uygulamanın renk paleti. Renk değiştirmek tek yerden yapılır.
    //
    // Palet logodan türetildi. Logonun kendi paleti iki renk:
    //   #FE6F13  turuncu       (ton  23°, doygunluk %99)
    //   #232B31  koyu arduvaz  (ton 206°, doygunluk %17)
    //
    // Nötrlerin tamamı arduvazın ton ailesinden (serin gri, ton ~210°,
    // düşük doygunluk); turuncu tek vurgu rengi. Önceki palette yeşil
    // (108,120,104), mavi (59,130,246) ve krem (255,252,240) vardı —
    // logoda bu üç ailenin hiçbiri yok, uyumsuzluğun kaynağı buydu.
    //
    // Buraya yalnızca arayüzün kendi renkleri girer. Aylık planların
    // kullanıcı tarafından seçilen renkleri veri sayılır; onlar
    // MonthlyTaskForm'daki paletten gelir.
    internal static class Theme
    {
        // ── ANA PALET ────────────────────────────────────────
        public static readonly Color Background = Color.FromArgb(245, 246, 248);
        public static readonly Color Header     = Color.FromArgb(254, 111, 19);
        public static readonly Color Accent     = Color.FromArgb(61, 72, 82);
        public static readonly Color Text       = Color.FromArgb(35, 43, 49);
        public static readonly Color SubText    = Color.FromArgb(107, 117, 126);
        public static readonly Color Border     = Color.FromArgb(200, 207, 214);
        public static readonly Color Card       = Color.FromArgb(223, 227, 232);
        public static readonly Color CardHover  = Color.FromArgb(233, 236, 239);

        // ── TAKVİM IZGARASI (CalendarPanel varsayılanı) ──────
        public static readonly Color CalendarDay = Color.FromArgb(223, 227, 232);

        // ── HAFTALIK GÖRÜNÜM (MainForm) ──────────────────────
        public static readonly Color TaskAccent    = Color.FromArgb(254, 111, 19);
        public static readonly Color TaskSubText   = Color.FromArgb(107, 117, 126);
        public static readonly Color TodayColumn   = Color.FromArgb(255, 244, 236);
        public static readonly Color TodayBadge    = Color.FromArgb(35, 43, 49);
        public static readonly Color DayHeader     = Color.FromArgb(138, 147, 155);
        public static readonly Color DayHeaderText = Color.FromArgb(45, 54, 62);
        public static readonly Color DoneCard      = Color.FromArgb(240, 242, 244);
        public static readonly Color DoneAccent    = Color.FromArgb(176, 184, 191);

        // ── AYLIK GÖRÜNÜM (MonthlyView / MonthlyTaskForm) ────
        public static readonly Color MonthlyInk       = Color.FromArgb(35, 43, 49);
        public static readonly Color MonthlySubText   = Color.FromArgb(107, 117, 126);
        public static readonly Color MonthlyBorder    = Color.FromArgb(200, 207, 214);
        public static readonly Color MonthlyHeader    = Color.FromArgb(254, 111, 19);
        public static readonly Color MonthlyCard      = Color.FromArgb(250, 251, 252);
        public static readonly Color MonthlyDay       = Color.FromArgb(226, 230, 234);
        public static readonly Color MonthlyToday     = Color.FromArgb(61, 72, 82);
        public static readonly Color MonthlyNavButton = Color.FromArgb(233, 236, 239);

        // ── HEDEF DEFTERİ (MonthlyView sağ panel) ────────────
        public static readonly Color NotePaper  = Color.FromArgb(252, 252, 253);
        public static readonly Color NoteLine   = Color.FromArgb(212, 218, 224);
        public static readonly Color NoteInk    = Color.FromArgb(35, 43, 49);
        public static readonly Color NoteDone   = Color.FromArgb(160, 169, 177);
        public static readonly Color NoteSubInk = Color.FromArgb(61, 72, 82);

        // ── GÖLGE ────────────────────────────────────────────
        // Yarı saydam siyah; altındaki zeminin üstüne biniyor, o yüzden
        // paletin bir tonu değil alfa değeri.
        public static readonly Color Golge = Color.FromArgb(60, 0, 0, 0);

        // ── DURUM RENKLERİ ───────────────────────────────────
        // Kırmızı turuncuya komşu; ayrımı ton değil parlaklık sağlıyor.
        public static readonly Color Danger = Color.FromArgb(217, 45, 32);
        public static readonly Color Star   = Color.FromArgb(232, 163, 23);
    }
}

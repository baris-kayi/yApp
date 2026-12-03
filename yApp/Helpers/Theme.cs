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
    // düşük doygunluk); turuncu tek vurgu rengi.
    //
    // ── TURUNCU ZEMİN DEĞİL VURGUDUR ─────────────────────────
    // Önceki palette turuncu geniş alan dolgusu olarak kullanılıyordu:
    // tam genişlikte başlık şeridi, avatar bloğu, her birincil düğme.
    // Doygunluğu %99 olan bir renk geniş alanda yorucu olur ve asıl
    // işini — dikkat çekmeyi — yapamaz hale gelir. Artık ters kurulu:
    // geniş alanlar nötr, turuncu yalnızca küçük ve anlamlı öğelerde.
    // Bir ekranda tek bir turuncu dolgu olmalı: birincil eylem.
    //
    // ── OKUNABİLİRLİK ÖLÇÜLDÜ ────────────────────────────────
    // Parlak turuncu üstünde beyaz metin 2,80:1'di; WCAG eşiği 4,5:1.
    // Yani her başlık ve her birincil düğme yazısı eşiğin altındaydı.
    // Metin taşıyan turuncu yüzeyler bu yüzden koyulaştı (Header,
    // beyazla 5,18:1). Parlak turuncu yalnızca metin taşımayan
    // yerlerde kaldı (Marka).
    //
    // Buradaki her çift RenkTestleri'nde ölçülüyor; eşiğin altına
    // düşen bir değer testi kırar.
    //
    // Buraya yalnızca arayüzün kendi renkleri girer. Aylık planların
    // kullanıcı tarafından seçilen renkleri veri sayılır; onlar
    // MonthlyTaskForm'daki paletten gelir.
    internal static class Theme
    {
        // ── YÜZEY MERDİVENİ ──────────────────────────────────
        // Tek doğruluk kaynağı: aşağıdaki bütün yüzey adları bu üç
        // basamaktan türüyor, böylece ikisi birbirinden kayamaz.
        //
        // Eski palette merdiven TERSTİ: kart (223) zeminden (245) daha
        // koyuydu, yani kartlar yüzeyden kalkmış gibi değil zemine
        // açılmış delik gibi okunuyordu. Üstelik tek bir ad (Card) dört
        // ayrı işi yapıyordu — kart, panel dolgusu, ilerleme çubuğu
        // yuvası ve düğme zemini. Artık her rolün kendi adı var.
        //
        //   Canvas   uygulamanın zemini, içerik alanı
        //   Surface  bunun üstüne çıkan her şey: kart, panel, kâğıt
        //   Sunken   bir Surface'in İÇİNDEKİ girinti: hover, gün karesi
        public static readonly Color Canvas  = Color.FromArgb(233, 237, 241);
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);
        public static readonly Color Sunken  = Color.FromArgb(244, 247, 249);
        public static readonly Color Border  = Color.FromArgb(211, 218, 225);

        // ── MÜREKKEP ─────────────────────────────────────────
        public static readonly Color Text    = Color.FromArgb( 27,  34,  41);
        public static readonly Color SubText = Color.FromArgb( 86,  98, 110);
        public static readonly Color Accent  = Color.FromArgb( 51,  65,  78);

        // ── MARKA ────────────────────────────────────────────
        // HeaderBar: geniş başlık şeridi. Metin taşıdığı için nötr ve
        // koyu; beyazla 14,19:1.
        public static readonly Color HeaderBar = Color.FromArgb(34, 44, 53);

        // Header: arayüzdeki TEK turuncu. Üç rolde birden çalışması
        // gerekiyor ve üçünü de geçmesi şart:
        //
        //   dolgu, üstünde beyaz yazı    5,48:1
        //   Surface üstünde yazı         5,48:1
        //   Canvas üstünde yazı          4,66:1
        //
        // Logonun ham turuncusu (#FE6F13) ayrı bir ad olarak duruyordu;
        // hiçbir yerde kullanılmadığı için silindi. İki turuncu zaten
        // palet kokusu olurdu — parlak ton logonun kendisinde yaşıyor,
        // arayüz okunabilir olanı kullanıyor.
        //
        // #C2410C denenmişti: Surface üstünde 5,18:1 ile geçiyor ama
        // Canvas üstünde 4,40:1'e düşüyordu. Gözle fark edilmedi,
        // RenkTestleri yakaladı.
        public static readonly Color Header = Color.FromArgb(188, 62, 11);

        // ── DÜĞME ROLLERİ ────────────────────────────────────
        // Değerleri merdivenden geliyor; ayrı adları olmasının sebebi
        // çağrı yerinin ne demek istediğini söylemesi. Eskiden "iptal"
        // düğmesi de "kart" da Theme.Card'dı; kart beyazlayınca düğme
        // kartın içinde görünmez oldu ve bunu ancak pikselden gördüm.
        // Birincil eylem: bir ekranda yalnızca BİR tane olmalı ve
        // turuncu yalnızca burada geniş dolgu olarak görünür.
        // MonthlyView'ın "+ Add Task" düğmesi Theme.MonthlyToday
        // kullanıyordu — yani "bugün işareti" rengi — ve bu yüzden
        // MainForm'daki aynı eylemden farklı görünüyordu.
        public static readonly Color ButonBirincil = Header;

        public static readonly Color ButonSessiz = Surface;   // iptal, ok
        public static readonly Color ButonSessizYazi = SubText;

        // ── TAKVİM IZGARASI (CalendarPanel varsayılanı) ──────
        public static readonly Color CalendarDay = Sunken;

        // ── HAFTALIK GÖRÜNÜM (MainForm) ──────────────────────
        // DayHeader eskiden orta gri bir blok (138,147,155) idi; yedi
        // kolonun üstünde çamurlu bir şerit oluşturuyordu ve üstündeki
        // yazı 3,94:1'de kalıyordu. Artık açık; bugünün koyu başlığı
        // böylece gerçekten öne çıkıyor.
        public static readonly Color TaskAccent    = Header;
        public static readonly Color TaskSubText   = SubText;
        public static readonly Color TodayColumn   = Color.FromArgb(255, 244, 234);
        public static readonly Color TodayBadge    = HeaderBar;
        public static readonly Color DayHeader     = Color.FromArgb(215, 222, 229);
        public static readonly Color DayHeaderText = Text;
        public static readonly Color DoneCard      = Sunken;

        // Bitmiş görevin sol şeridi. 141,153,166 iken 2,90:1'de kalıp
        // 3,0 eşiğini kıl payı kaçırıyordu.
        public static readonly Color DoneAccent    = Color.FromArgb(133, 145, 157);

        // İlerleme çubuğunun boş yuvası. Canvas üstünde durduğu için
        // Sunken değil Surface: Sunken olsaydı 1,09:1'de kalır ve
        // "0 / 4" durumunda çubuk hiç görünmezdi.
        public static readonly Color TrackBos      = Surface;

        // ── AYLIK GÖRÜNÜM (MonthlyView / MonthlyTaskForm) ────
        public static readonly Color MonthlyInk       = Text;
        public static readonly Color MonthlySubText   = SubText;
        public static readonly Color MonthlyBorder    = Border;
        public static readonly Color MonthlyHeader    = Header;
        public static readonly Color MonthlyCard      = Surface;
        public static readonly Color MonthlyDay       = Sunken;
        public static readonly Color MonthlyToday     = HeaderBar;
        public static readonly Color MonthlyNavButton = Canvas;

        // ── HEDEF DEFTERİ (MonthlyView sağ panel) ────────────
        public static readonly Color NotePaper  = Surface;
        public static readonly Color NoteLine   = Border;
        public static readonly Color NoteInk    = Text;
        public static readonly Color NoteDone   = Color.FromArgb(125, 136, 147);
        public static readonly Color NoteSubInk = SubText;

        // ── GÖLGE ────────────────────────────────────────────
        // Yarı saydam siyah; altındaki zeminin üstüne biniyor, o yüzden
        // paletin bir tonu değil alfa değeri.
        public static readonly Color Golge = Color.FromArgb(38, 0, 0, 0);

        // ── DURUM RENKLERİ ───────────────────────────────────
        // İkisi de ölçüldü: Danger beyaz yazıyla 5,43:1, Star zemine
        // karşı 3,47:1 (metin değil simge; bileşen eşiği 3:1).
        public static readonly Color Danger = Color.FromArgb(192, 57, 47);
        public static readonly Color Star   = Color.FromArgb(169, 115, 10);
    }
}

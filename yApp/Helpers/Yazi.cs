using System.Drawing;

namespace yApp.Helpers
{
    // Uygulamanın yazı ölçeği. Theme ile aynı mantık: font seçimi tek yerden.
    //
    // ── TEK AİLE ─────────────────────────────────────────────
    // Önce altı aile vardı (Segoe UI, Trebuchet MS, Georgia, Calibri,
    // Segoe Script, Palatino Linotype), sonra ikiye indi: Segoe UI
    // arayüz, Georgia "gösterim". İki aile hiyerarşi kurmadı,
    // çekişti — Georgia tarih, isim, sayı, başlık ve selamlamada,
    // yani altı ayrı rolde, üstelik Segoe ile benzer puntolarda
    // kullanılıyordu. Georgia 1993'te tarayıcıda gövde metni için
    // çizilmiş bir ekran serifi; düz bir arayüzde kalın+italik
    // kullanılınca tarihli duruyordu. Artık tek aile var.
    //
    // ── AĞIRLIK HİYERARŞİYİ YAPIYORDU ────────────────────────
    // 22 fontun 13'ü kalındı. Her şey kalın olunca hiçbir şey
    // vurgulu değil. Eksik olan ara basamaktı: Segoe UI Semibold
    // sistemde var ama hiç kullanılmıyordu, bu yüzden Regular'dan
    // Bold'a sıçranıyordu. Artık üç basamak var:
    //
    //   Regular   gövde, ikincil metin, simgeler
    //   Semibold  başlıklar, düğmeler, tarihler, etiketler
    //   Bold      yalnızca Baslik — tek en güçlü basamak
    //
    // ── ÖLÇEK ────────────────────────────────────────────────
    // On iki punto vardı (8,9,10,11,12,13,14,15,16,18,20,28) ve
    // aralarında bir oran yoktu; ölçek değil listeydi. Hiçbir punto
    // BÜYÜTÜLMEDİ — taşma riski almamak için yalnızca sadeleşti.
    //
    // Alanlar static readonly: her çizimde yeni Font üretilmiyor. Bu aynı
    // zamanda MonthlyView'daki sızıntıyı da kapatıyor — orada her tik
    // değişiminde yeni font atanıp eskisi bırakılıyordu.
    internal static class Yazi
    {
        private const string Arayuz = "Segoe UI";
        private const string Orta   = "Segoe UI Semibold";

        // ── ARAYÜZ ───────────────────────────────────────────
        public static readonly Font Baslik =
            new Font(Arayuz, 15, FontStyle.Bold);        // form başlık şeritleri
        public static readonly Font AltBaslik =
            new Font(Orta, 13);                          // bölüm ve ay başlıkları
        public static readonly Font Giris =
            new Font(Arayuz, 11);                        // metin giriş kutuları
        public static readonly Font Govde =
            new Font(Arayuz, 10);                        // varsayılan metin
        public static readonly Font GovdeKalin =
            new Font(Orta, 10);                          // düğmeler
        public static readonly Font GovdeCizili =
            new Font(Arayuz, 10, FontStyle.Strikeout);   // tamamlanmış satır
        public static readonly Font Kucuk =
            new Font(Arayuz, 9);                         // açıklama, ikincil metin
        public static readonly Font KucukKalin =
            new Font(Orta, 9);                           // küçük düğmeler, onay kutuları
        public static readonly Font Etiket =
            new Font(Orta, 8);                           // BÜYÜK HARF alan etiketleri
        public static readonly Font Mikro =
            new Font(Arayuz, 8);                         // sayaçlar, ince notlar

        // ── SİMGE VE GÖSTERGELER ─────────────────────────────
        public static readonly Font SimgeKucuk =
            new Font(Orta, 12);                          // dialoglardaki ‹ ›
        public static readonly Font Simge =
            new Font(Orta, 14);                          // ana gezinmedeki ‹ ›
        public static readonly Font Saat =
            new Font(Orta, 16);                          // başlıktaki saat
        public static readonly Font Ikon =
            new Font(Arayuz, 18);                        // kart ve istatistik ikonları
        public static readonly Font ProfilSimge =
            new Font(Arayuz, 20);                        // profil düğmesi
        public static readonly Font Avatar =
            new Font(Arayuz, 28);                        // profil dairesi

        // ── GÖSTERİM ─────────────────────────────────────────
        // Eskiden Georgia idi. İtalik bütünüyle kalktı: "Good day,"
        // selamlaması davetiye gibi duruyordu.
        public static readonly Font Gosterim =
            new Font(Orta, 15);                          // "Monthly Goals / Plans"
        public static readonly Font GosterimAlt =
            new Font(Orta, 10);
        public static readonly Font Tarih =
            new Font(Orta, 13);                          // gün tarihi, hafta aralığı
        public static readonly Font TarihOrta =
            new Font(Orta, 12);                          // arama özeti, profil adı
        public static readonly Font TarihKucuk =
            new Font(Orta, 11);                          // yıl, kart başlığı, sayaçlar
        public static readonly Font Selamlama =
            new Font(Arayuz, 11);                        // "Good day, ..."
    }
}

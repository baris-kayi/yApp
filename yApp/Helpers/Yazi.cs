using System.Drawing;

namespace yApp.Helpers
{
    // Uygulamanın yazı ölçeği. Theme ile aynı mantık: font seçimi tek yerden.
    //
    // Önceden altı aile (Segoe UI, Trebuchet MS, Georgia, Calibri, Segoe
    // Script, Palatino Linotype) ve ölçeği olmayan on dört punto vardı;
    // Trebuchet ile Segoe UI aynı işi, Calibri ile Segoe UI aynı işi
    // yapıyordu. Artık iki aile var:
    //
    //   Segoe UI — arayüzün tamamı
    //   Georgia  — yalnızca "gösterim" anları: tarih, isim, sayı
    //
    // Alanlar static readonly: her çizimde yeni Font üretilmiyor. Bu aynı
    // zamanda MonthlyView'daki sızıntıyı da kapatıyor — orada her tik
    // değişiminde yeni font atanıp eskisi bırakılıyordu.
    internal static class Yazi
    {
        private const string Arayuz   = "Segoe UI";
        private const string Gosterge = "Georgia";

        // ── ARAYÜZ ───────────────────────────────────────────
        public static readonly Font Baslik =
            new Font(Arayuz, 15, FontStyle.Bold);        // form başlık şeritleri
        public static readonly Font AltBaslik =
            new Font(Arayuz, 13, FontStyle.Bold);        // bölüm ve ay başlıkları
        public static readonly Font Giris =
            new Font(Arayuz, 11);                        // metin giriş kutuları
        public static readonly Font Govde =
            new Font(Arayuz, 10);                        // varsayılan metin
        public static readonly Font GovdeKalin =
            new Font(Arayuz, 10, FontStyle.Bold);        // düğmeler
        public static readonly Font GovdeCizili =
            new Font(Arayuz, 10, FontStyle.Strikeout);   // tamamlanmış satır
        public static readonly Font Kucuk =
            new Font(Arayuz, 9);                         // açıklama, ikincil metin
        public static readonly Font KucukKalin =
            new Font(Arayuz, 9, FontStyle.Bold);         // küçük düğmeler, onay kutuları
        public static readonly Font Etiket =
            new Font(Arayuz, 8, FontStyle.Bold);         // BÜYÜK HARF alan etiketleri
        public static readonly Font Mikro =
            new Font(Arayuz, 8);                         // sayaçlar, ince notlar

        // ── SİMGE VE GÖSTERGELER ─────────────────────────────
        public static readonly Font SimgeKucuk =
            new Font(Arayuz, 12, FontStyle.Bold);        // dialoglardaki ‹ ›
        public static readonly Font Simge =
            new Font(Arayuz, 14, FontStyle.Bold);        // ana gezinmedeki ‹ ›
        public static readonly Font Saat =
            new Font(Arayuz, 16, FontStyle.Bold);        // başlıktaki saat
        public static readonly Font Ikon =
            new Font(Arayuz, 18);                        // kart ve istatistik ikonları
        public static readonly Font ProfilSimge =
            new Font(Arayuz, 20);                        // profil düğmesi
        public static readonly Font Avatar =
            new Font(Arayuz, 28);                        // profil dairesi

        // ── GÖSTERİM (Georgia) ───────────────────────────────
        public static readonly Font Gosterim =
            new Font(Gosterge, 15, FontStyle.Bold);      // "Monthly Goals / Plans"
        public static readonly Font GosterimAlt =
            new Font(Gosterge, 10, FontStyle.Bold | FontStyle.Italic);
        public static readonly Font Tarih =
            new Font(Gosterge, 13, FontStyle.Bold);      // gün tarihi, hafta aralığı
        public static readonly Font TarihOrta =
            new Font(Gosterge, 12, FontStyle.Bold);      // arama özeti, profil adı
        public static readonly Font TarihKucuk =
            new Font(Gosterge, 11, FontStyle.Bold);      // yıl, kart başlığı, sayaçlar
        public static readonly Font Selamlama =
            new Font(Gosterge, 11, FontStyle.Italic);    // "Good day, ..."
    }
}

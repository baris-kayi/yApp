using System;
using System.Drawing;

namespace yApp.Helpers
{
    // Mantıksal pikselden aygıt pikseline çeviri.
    //
    // Yerleşim kodu ölçüleri 96 DPI varsayarak yazıyor (`new Size(137, 20)`).
    // Yazı tipleri ise punto cinsinden, yani fiziksel birim: ölçüldü
    // (2026-12-02) Segoe UI 10pt 96 DPI'de 17,73px, 144 DPI'de 26,60px —
    // tam 1,50 kat. Yani DPI büyüyünce yazı kendiliğinden büyüyor, kutular
    // büyümüyor. Bu yüzden `Yazi` bu çeviriden GEÇMEZ; geçerse iki kez
    // ölçeklenir. Ölçeklenmesi gereken yalnızca koordinatlar ve ölçüler.
    //
    // Süreç DPI farkındalığı bildirmediği sürece Windows her zaman 96 DPI
    // bildiriyor, yani katsayı 1,0 ve bu sınıf hiçbir şeyi değiştirmiyor.
    // Farkındalık (`app.manifest`) bilerek en sona bırakıldı: ondan önce
    // 335 koordinat çağrı yerinin çevrilmesi gerekiyor, yoksa yazı büyür
    // kutu büyümez ve %150'de 11, %175'te 37 etiket kesilir.
    internal static class Olcek
    {
        private const double TemelDpi = 96.0;

        private static double? katsayi;

        // 96 DPI'de 1,0. İlk kullanımda bir kez okunup saklanıyor —
        // Graphics.FromHwnd bir GDI çağrısı, her P() için yapılmamalı.
        //
        // Tek değer okunuyor: çalışırken monitör değiştirmek (monitör
        // başına DPI) bu adımın kapsamı dışında.
        public static double Katsayi
        {
            get
            {
                if (katsayi == null) katsayi = DpiOku();
                return katsayi.Value;
            }
        }

        // ── ÇEVİRİ ───────────────────────────────────────────────

        // DİKKAT: komşu öğeler ölçeklenmiş MUTLAK koordinattan
        // konumlandırılmalı, ölçeklenmiş farkların toplamından değil.
        // P(a) + P(b) ile P(a + b) yuvarlama yüzünden 1 piksel
        // ayrışabilir; farkları toplayan kod yan yana duran kutular
        // arasında boşluk açar.
        //
        // Çalışma anında hesaplanan değerler (panel genişliği, kolon
        // genişliği) ZATEN aygıt pikselidir; onlar bu çeviriden
        // geçmez. Yalnızca kodda yazılı sabitler geçer.
        public static int P(int mantiksal)
        {
            if (mantiksal == 0) return 0;

            return (int)Math.Round(mantiksal * Katsayi,
                MidpointRounding.AwayFromZero);
        }

        public static Size P(Size mantiksal)
        {
            return new Size(P(mantiksal.Width), P(mantiksal.Height));
        }

        public static Point P(Point mantiksal)
        {
            return new Point(P(mantiksal.X), P(mantiksal.Y));
        }

        // ── TEST KANCASI ─────────────────────────────────────────

        // Ekran ayarına dokunmadan %125/%150/%175 davranışını sınamak
        // için. Testler [assembly: DoNotParallelize] ile sırayla koştuğu
        // için paylaşılan statik güvenli; her test sonunda sıfırlanmalı.
        internal static void KatsayiAyarla(double yeni)
        {
            if (yeni <= 0)
                throw new ArgumentOutOfRangeException("yeni",
                    "Ölçek katsayısı pozitif olmalı.");

            katsayi = yeni;
        }

        internal static void KatsayiSifirla()
        {
            katsayi = null;
        }

        private static double DpiOku()
        {
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                    return g.DpiX / TemelDpi;
            }
            catch (Exception)
            {
                // Ölçü alınamazsa ölçeklemeden devam etmek, yanlış bir
                // katsayıyla yerleşimi bozmaktan iyidir.
                return 1.0;
            }
        }
    }
}

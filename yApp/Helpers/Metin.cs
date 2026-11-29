using System;
using System.Text;

namespace yApp.Helpers
{
    // Arama eşleştirmesi: büyük/küçük harf ayrımını Türkçe harflerde de
    // yok sayar ve bunu makinenin bölge ayarından bağımsız yapar.
    //
    // Neden stok karşılaştırma yetmedi: .NET'in
    // StringComparison.CurrentCultureIgnoreCase'i harman (collation)
    // tablosuna bakar; o tablo İ↔i ve I↔ı çiftlerini eşlemez. Sonuç hem
    // eksik hem de kurulumdan kuruluma değişiyordu:
    //
    //   en-US'te   "ışık" → "Işık almak"    bulunamıyordu
    //   en-US'te   "İş"   → "iş toplantısı" bulunamıyordu
    //   tr-TR'de   "KITAP" → "Kitap okuma"  bulunamıyordu
    //
    // SQLite'ın LIKE'ı da aynı işi yapamadığı için eşleştirme zaten C#
    // tarafına alınmıştı; eksik olan, karşılaştırmanın kendisiydi.
    //
    // Yöntem: iki metni de karşılaştırmadan önce aynı kalıba sokmak
    // (katlamak), sonra Ordinal karşılaştırmak. Ordinal olduğu için
    // sonuç her makinede birebir aynı.
    internal static class Metin
    {
        // Katlama i ailesinin dördünü (i, ı, İ, I) tek harfe indirir.
        // Türkçe'de ı ile i ayrı harflerdir, yani bu katlama dilbilgisi
        // açısından gevşek: "ısı" araması "isi" geçen kaydı da getirir.
        // Arama kutusu için bilerek böyle — kullanıcı aradığını hiç
        // bulamamaktansa bir fazla sonuç görsün. Birkaç düzine görevlik
        // bir listede bunun pratikte maliyeti yok.
        //
        // Geri kalan harfler ToLowerInvariant'a bırakılır; Ş, Ğ, Ç, Ö, Ü
        // Türkçe'ye özgü bir kural gerektirmez, invariant tablo onları
        // doğru küçültür.
        public static string Katla(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return metin;

            StringBuilder katlanmis = new StringBuilder(metin.Length);

            foreach (char harf in metin)
            {
                switch (harf)
                {
                    case 'i':
                    case 'ı':
                    case 'İ':
                    case 'I':
                        katlanmis.Append('i');
                        break;
                    default:
                        katlanmis.Append(char.ToLowerInvariant(harf));
                        break;
                }
            }

            return katlanmis.ToString();
        }

        // Aranan terim metnin içinde geçiyor mu? Joker karakter yok;
        // % ve _ harfi harfine aranır.
        public static bool Iceriyor(string metin, string aranan)
        {
            if (string.IsNullOrEmpty(metin) || string.IsNullOrEmpty(aranan))
                return false;

            return Katla(metin).IndexOf(Katla(aranan),
                       StringComparison.Ordinal) >= 0;
        }
    }
}

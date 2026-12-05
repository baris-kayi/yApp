using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace yApp.Helpers
{
    // Profil fotoğrafının hazırlanması, okunması ve daire içinde
    // çizilmesi. Üç iş de birden fazla yerde gerekiyor: fotoğraf hem
    // profil ekranındaki büyük dairede hem ana ekranın köşesindeki
    // küçük düğmede görünüyor.
    internal static class ProfilResmi
    {
        // Saklanan kenar uzunluğu. Kullanıcı 12 megapiksellik bir
        // telefon fotoğrafı seçebilir; onu olduğu gibi saklamak
        // veritabanını birkaç MB şişirir ve her yedekte o ağırlık
        // tekrar kopyalanır. 256 piksel, en büyük kullanıldığı yer
        // olan 80 piksellik daireye %300 ölçekte bile yetiyor.
        internal const int Kenar = 256;

        // Dosyadan okuyup kareye kırpar, Kenar'a indirir ve PNG
        // baytları döndürür. Okunamayan/bozuk dosyada null döner.
        internal static byte[] Hazirla(string dosyaYolu)
        {
            // Image.FromFile dosyayı kilitli tutuyor: kullanıcı
            // seçtiği dosyayı sonra silemez ya da taşıyamaz. Baytları
            // okuyup bellekten açmak bu kilidi kurmuyor.
            byte[] ham;
            try
            {
                ham = File.ReadAllBytes(dosyaYolu);
            }
            catch (Exception)
            {
                return null;
            }

            try
            {
                using (MemoryStream giris = new MemoryStream(ham))
                using (Image kaynak = Image.FromStream(giris))
                    return Kareye(kaynak);
            }
            catch (Exception)
            {
                // Resim olmayan ya da bozuk dosya: ArgumentException,
                // OutOfMemoryException (GDI+ bozuk resme bunu atıyor)
                // ve ExternalException gelebiliyor.
                return null;
            }
        }

        // Ortadan kare kırpıp Kenar x Kenar PNG üretir.
        private static byte[] Kareye(Image kaynak)
        {
            // Kısa kenar kadar kare, ortadan: dikey bir portrede
            // yüzün genelde üst yarıda olmasını kollamıyoruz ama
            // kenarları keyfî kırpmaktan iyi.
            int kisa = Math.Min(kaynak.Width, kaynak.Height);
            Rectangle kirpma = new Rectangle(
                (kaynak.Width - kisa) / 2,
                (kaynak.Height - kisa) / 2,
                kisa, kisa);

            using (Bitmap hedef = new Bitmap(Kenar, Kenar,
                PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(hedef))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.DrawImage(kaynak,
                        new Rectangle(0, 0, Kenar, Kenar),
                        kirpma, GraphicsUnit.Pixel);
                }

                using (MemoryStream cikis = new MemoryStream())
                {
                    hedef.Save(cikis, ImageFormat.Png);
                    return cikis.ToArray();
                }
            }
        }

        // Saklanan baytlardan resim üretir. Bozuksa null döner —
        // çağıran o zaman varsayılan simgeyi çizer.
        internal static Image Yukle(byte[] ham)
        {
            if (ham == null || ham.Length == 0) return null;

            try
            {
                // Akış Image'ın ömrü boyunca açık kalmalı; GDI+
                // baytları tembel okuyor. Bu yüzden using YOK: akışı
                // resim atılınca çöp toplayıcı topluyor.
                MemoryStream giris = new MemoryStream(ham);
                return Image.FromStream(giris);
            }
            catch (Exception)
            {
                return null;
            }
        }

        // Resmi daire içine kırparak çizer. Kare olmayan bir resim
        // gelirse de bozulmadan dursun diye kısa kenardan ortalanıyor.
        internal static void DaireCiz(Graphics g, Image resim, Rectangle daire)
        {
            if (resim == null) return;

            SmoothingMode eskiPuruz = g.SmoothingMode;
            InterpolationMode eskiAra = g.InterpolationMode;
            Region eskiKirpma = g.Clip;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            try
            {
                using (GraphicsPath yol = new GraphicsPath())
                {
                    yol.AddEllipse(daire);
                    g.Clip = new Region(yol);
                    g.DrawImage(resim, daire);
                }
            }
            finally
            {
                // Clip bir kopya döndürüyor; geri yazılıp atılması
                // gerek, yoksa her çizimde bir Region sızar.
                Region yeni = g.Clip;
                g.Clip = eskiKirpma;
                yeni.Dispose();
                eskiKirpma.Dispose();

                g.SmoothingMode = eskiPuruz;
                g.InterpolationMode = eskiAra;
            }
        }
    }
}

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;
using yApp.Helpers;
using yApp.Services;

namespace yApp.Tests
{
    // Profil fotoğrafı: hazırlama (kırpma/küçültme), saklama ve
    // taşıma. Fotoğraf dosya olarak değil veritabanında tutuluyor;
    // sebebi BackupManager'ın yalnızca taskflow.db'yi kopyalaması —
    // yan dosya yedeğe girmez ve geri yüklemeden sonra kaybolurdu.
    [TestClass]
    public class ProfilFotografiTestleri : TestTemeli
    {
        [TestInitialize]
        public void VeritabaniniKur()
        {
            DatabaseManager.InitializeDatabase();
        }

        // ── HAZIRLAMA ────────────────────────────────────────────

        // Diskte geçici bir resim üretir ve yolunu döndürür.
        private string ResimYaz(string ad, int genislik, int yukseklik)
        {
            string yol = Path.Combine(VeriKlasoru, ad);

            using (Bitmap bmp = new Bitmap(genislik, yukseklik))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.SteelBlue);
                    // Ortada bir şekil: kırpmanın ortadan alındığını
                    // gözle de doğrulanabilir kılıyor.
                    g.FillEllipse(Brushes.Gold, genislik / 4, yukseklik / 4,
                        genislik / 2, yukseklik / 2);
                }
                bmp.Save(yol, ImageFormat.Png);
            }
            return yol;
        }

        private static Size Olcu(byte[] png)
        {
            using (MemoryStream akis = new MemoryStream(png))
            using (Image resim = Image.FromStream(akis))
                return resim.Size;
        }

        // Kare olmayan resim bozulmadan kareye inmeli: oranı koruyup
        // ortadan kırpıyoruz, esnetmiyoruz.
        [TestMethod]
        public void KareOlmayanResimKareyeKirpiliyor()
        {
            byte[] png = ProfilResmi.Hazirla(ResimYaz("genis.png", 600, 300));

            Assert.IsNotNull(png, "Geçerli resim okunamadı.");
            Assert.AreEqual(new Size(ProfilResmi.Kenar, ProfilResmi.Kenar),
                Olcu(png), "Sonuç kare değil.");
        }

        // Kullanıcı telefon fotoğrafı seçebilir. Olduğu gibi saklamak
        // veritabanını MB'larca şişirir ve o ağırlık HER yedekte
        // yeniden kopyalanır.
        [TestMethod]
        public void BuyukResimKucultulerekSaklaniyor()
        {
            string yol = ResimYaz("buyuk.png", 2400, 1800);
            long diskte = new FileInfo(yol).Length;

            byte[] png = ProfilResmi.Hazirla(yol);

            Assert.IsNotNull(png, "Büyük resim okunamadı.");
            Assert.AreEqual(new Size(ProfilResmi.Kenar, ProfilResmi.Kenar),
                Olcu(png), "Büyük resim küçültülmemiş.");
            Assert.IsTrue(png.Length < diskte,
                "Saklanan boyut kaynaktan küçük olmalı: kaynak "
                + diskte + ", saklanan " + png.Length);
        }

        // Resim olmayan bir dosya seçilirse çökmek yerine null
        // dönmeli; çağıran kullanıcıya uyarı gösteriyor.
        [TestMethod]
        public void ResimOlmayanDosyaNullDonuyor()
        {
            string yol = Path.Combine(VeriKlasoru, "metin.png");
            File.WriteAllText(yol, "bu bir resim değil");

            Assert.IsNull(ProfilResmi.Hazirla(yol),
                "Bozuk dosya kabul edildi.");
        }

        [TestMethod]
        public void OlmayanDosyaNullDonuyor()
        {
            Assert.IsNull(ProfilResmi.Hazirla(
                Path.Combine(VeriKlasoru, "yok-boyle-bir-dosya.png")),
                "Olmayan dosya kabul edildi.");
        }

        // Image.FromFile seçilen dosyayı kilitli tutuyor ve kullanıcı
        // onu sonradan silemiyor/taşıyamıyor. Hazirla baytları okuyup
        // bellekten açıyor; bu test o sözleşmeyi kilitliyor.
        [TestMethod]
        public void SecilenDosyaKilitliKalmiyor()
        {
            string yol = ResimYaz("kilit.png", 400, 400);

            Assert.IsNotNull(ProfilResmi.Hazirla(yol), "Resim okunamadı.");

            // Kilit kalsaydı burada IOException gelirdi.
            File.Delete(yol);
            Assert.IsFalse(File.Exists(yol), "Dosya silinemedi.");
        }

        // ── SAKLAMA ──────────────────────────────────────────────

        [TestMethod]
        public void FotografSecilmemisseNullDonuyor()
        {
            Assert.IsNull(LibraryService.GetProfilePhoto(),
                "Boş profilde fotoğraf var göründü.");
        }

        [TestMethod]
        public void KaydedilenFotografAyniBaytlarlaGeriGeliyor()
        {
            byte[] png = ProfilResmi.Hazirla(ResimYaz("kaydet.png", 500, 500));
            LibraryService.SaveProfilePhoto(png);

            byte[] geri = LibraryService.GetProfilePhoto();

            Assert.IsNotNull(geri, "Fotoğraf okunamadı.");
            CollectionAssert.AreEqual(png, geri,
                "Baytlar gidiş dönüşte değişti.");
        }

        [TestMethod]
        public void NullVermekFotografiKaldiriyor()
        {
            LibraryService.SaveProfilePhoto(
                ProfilResmi.Hazirla(ResimYaz("kaldir.png", 300, 300)));
            Assert.IsNotNull(LibraryService.GetProfilePhoto(),
                "Kurgu geçersiz: fotoğraf hiç kaydedilmemiş.");

            LibraryService.SaveProfilePhoto(null);

            Assert.IsNull(LibraryService.GetProfilePhoto(),
                "Fotoğraf kaldırılmadı.");
        }

        // Profil satırı henüz yokken fotoğraf kaydedilirse UPDATE
        // hiçbir satıra dokunmaz ve fotoğraf sessizce kaybolurdu.
        // Yeni kullanıcının adını girmeden fotoğraf seçmesi normal.
        [TestMethod]
        public void ProfilSatiriYokkenFotografKaydedilebiliyor()
        {
            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM Profile"),
                "Kurgu geçersiz: profil satırı zaten var.");

            byte[] png = ProfilResmi.Hazirla(ResimYaz("ilk.png", 300, 300));
            LibraryService.SaveProfilePhoto(png);

            CollectionAssert.AreEqual(png, LibraryService.GetProfilePhoto(),
                "Profil satırı yokken fotoğraf kaybolmuş.");
        }

        // SaveProfile yalnızca adı yazıyor. Fotoğrafı da ezseydi,
        // adını düzelten biri fotoğrafını kaybederdi.
        [TestMethod]
        public void AdiKaydetmekFotografiSilmiyor()
        {
            byte[] png = ProfilResmi.Hazirla(ResimYaz("korunsun.png", 300, 300));
            LibraryService.SaveProfilePhoto(png);

            LibraryService.SaveProfile("Ada", "Lovelace");

            CollectionAssert.AreEqual(png, LibraryService.GetProfilePhoto(),
                "Ad kaydedilince fotoğraf silindi.");
            CollectionAssert.AreEqual(new string[] { "Ada", "Lovelace" },
                LibraryService.GetProfile(), "Ad kaydedilmedi.");
        }

        // Fotoğraf değişince ad yerinde kalmalı: iki alan birbirinden
        // bağımsız yazılıyor.
        [TestMethod]
        public void FotografiKaydetmekAdiSilmiyor()
        {
            LibraryService.SaveProfile("Ada", "Lovelace");

            LibraryService.SaveProfilePhoto(
                ProfilResmi.Hazirla(ResimYaz("ad-kalsin.png", 300, 300)));

            CollectionAssert.AreEqual(new string[] { "Ada", "Lovelace" },
                LibraryService.GetProfile(),
                "Fotoğraf kaydedilince ad silindi.");
        }

        // ── TAŞIMA ───────────────────────────────────────────────

        // Eski kurulumlarda Profile tablosunda Photo sütunu yok.
        // Açılışta eklenmeli ve mevcut ad korunmalı.
        [TestMethod]
        public void EskiProfilTablosunaFotografSutunuEkleniyor()
        {
            // [TestInitialize] şemayı zaten güncel haliyle kurdu;
            // eski hali için Profile tablosunu baştan yazıyoruz.
            Calistir(@"
                DROP TABLE Profile;
                CREATE TABLE Profile (
                    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT,
                    LastName  TEXT);
                INSERT INTO Profile (FirstName, LastName)
                    VALUES ('Ada', 'Lovelace');");

            Assert.IsFalse(SutunVar("Profile", "Photo"),
                "Kurgu geçersiz: eski şemada Photo olmamalıydı.");

            DatabaseManager.InitializeDatabase();

            Assert.IsTrue(SutunVar("Profile", "Photo"),
                "Photo sütunu eklenmedi.");
            CollectionAssert.AreEqual(new string[] { "Ada", "Lovelace" },
                LibraryService.GetProfile(),
                "Taşıma mevcut adı kaybetti.");
            Assert.IsNull(LibraryService.GetProfilePhoto(),
                "Yeni sütun NULL başlamalı.");
        }

        // Fotoğrafın veritabanında durmasının asıl sebebi: yedeğe
        // girmesi. Yedek taskflow.db'nin kopyası olduğu için kopyada
        // da bulunmalı.
        [TestMethod]
        public void FotografYedeklenenDosyaninIcinde()
        {
            byte[] png = ProfilResmi.Hazirla(ResimYaz("yedek.png", 400, 400));
            LibraryService.SaveProfilePhoto(png);

            string kopya = Path.Combine(VeriKlasoru, "kopya.db");
            File.Copy(VeritabaniYolu, kopya);

            // Kopyayı doğrudan okuyoruz: uygulamanın veri klasörüne
            // değil, gerçekten dosyanın içine bakmış oluyoruz.
            byte[] kopyadaki = null;
            using (var conn = new System.Data.SQLite.SQLiteConnection(
                "Data Source=" + kopya + ";Version=3;"))
            {
                conn.Open();
                using (var cmd = new System.Data.SQLite.SQLiteCommand(
                    "SELECT Photo FROM Profile LIMIT 1", conn))
                {
                    object deger = cmd.ExecuteScalar();
                    kopyadaki = deger as byte[];
                }
            }

            CollectionAssert.AreEqual(png, kopyadaki,
                "Fotoğraf yedeklenen dosyada yok.");
        }
    }
}

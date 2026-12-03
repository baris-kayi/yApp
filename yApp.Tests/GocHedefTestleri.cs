using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using yApp.Database;

namespace yApp.Tests
{
    // Eski klasörden okuyan iki taşıma: veritabanı dosyasının taşınması
    // ve hedefler_YYYY_MM.json dosyalarının Goals tablosuna aktarılması.
    //
    // Bu ikisi 2026-12-03'e kadar HİÇ test edilmemişti. Sebebi
    // AppPaths.LegacyFolder'ın Application.StartupPath olması: testten
    // yönlendirilemiyordu. Artık YAPP_LEGACY_DIR ile yönlendiriliyor
    // (YAPP_DATA_DIR deseninin aynısı) ve TestTemeli her teste ayrı bir
    // miras klasörü veriyor.
    //
    // Kör noktanın büyüklüğü: uygulamanın kendi bin\Debug klasöründe
    // kullanıcının göç öncesi GERÇEK dosyaları duruyor
    // (hedefler_2026_04/05/06.json ve taskflow.db). Yani bu kod gerçek
    // veri üzerinde çalışmış ama hiçbir testi yoktu.
    //
    // Dosya biçimi gerçek dosyalardan doğrulandı: her satır "metin|0"
    // ya da "metin|1", UTF-8, 15 satır.
    [TestClass]
    public class GocHedefTestleri : TestTemeli
    {
        private void HedefDosyasi(string ad, params string[] satirlar)
        {
            MirasKlasoruKur();
            File.WriteAllLines(Path.Combine(MirasKlasoru, ad), satirlar);
        }

        private int HedefSayisi(string ay)
        {
            return Sayi("SELECT COUNT(*) FROM Goals WHERE YearMonth = '" + ay + "';");
        }

        // ── HEDEF DOSYALARI ──────────────────────────────────────

        [TestMethod]
        public void HedefDosyasiGoalsTablosunaAktarilir()
        {
            HedefDosyasi("hedefler_2026_06.json",
                "sinav calismasi|0",
                "kitap bitirmek|1");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(2, HedefSayisi("2026-06"),
                "İki satır iki hedef olmalı.");
            Assert.AreEqual("sinav calismasi",
                Metin("SELECT Title FROM Goals WHERE YearMonth='2026-06' AND Sira=0;"),
                "İlk satır Sira=0 olmalı.");
            Assert.AreEqual("0",
                Metin("SELECT IsCompleted FROM Goals WHERE Sira=0;"));
            Assert.AreEqual("kitap bitirmek",
                Metin("SELECT Title FROM Goals WHERE YearMonth='2026-06' AND Sira=1;"));
            Assert.AreEqual("1",
                Metin("SELECT IsCompleted FROM Goals WHERE Sira=1;"),
                "İkinci satırın tamamlanma bayrağı okunmalı.");
        }

        [TestMethod]
        public void MetnindeAyracOlanHedefSondanAyrilir()
        {
            // Ayraç sondan aranıyor, çünkü hedefin kendi metni '|'
            // içerebilir. Baştan arasaydı metin kesilirdi.
            HedefDosyasi("hedefler_2026_06.json", "a|b|c|1");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("a|b|c", Metin("SELECT Title FROM Goals;"),
                "Metin son ayraçtan ayrılmalı.");
            Assert.AreEqual("1", Metin("SELECT IsCompleted FROM Goals;"));
        }

        [TestMethod]
        public void AyracsizSatirAtlanir()
        {
            HedefDosyasi("hedefler_2026_06.json",
                "ayraci yok",
                "bunda var|1");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, HedefSayisi("2026-06"),
                "Ayraçsız satır atlanmalı.");
            Assert.AreEqual("bunda var", Metin("SELECT Title FROM Goals;"));
        }

        [TestMethod]
        public void BosMetinliSatirlarDaAktarilir()
        {
            // Kullanıcının gerçek dosyalarında bol bol "|0" satırı var:
            // arayüz 15 satır gösteriyor, boşlar da kaydediliyor.
            // Kaydetme yolu (MonthlyView.HedefleriKaydet) da boşları
            // atmıyor, yani aktarım onunla tutarlı.
            HedefDosyasi("hedefler_2026_06.json", "dolu|0", "|0", "|0");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(3, HedefSayisi("2026-06"),
                "Boş metinli satırlar da aktarılmalı (kaydetme yoluyla "
                + "tutarlı olsun diye).");
            Assert.AreEqual("", Metin("SELECT Title FROM Goals WHERE Sira=1;"));
        }

        [TestMethod]
        public void MevcutAyinUzerineYazilmaz()
        {
            // Önce tabloyu kur ve o aya elle bir hedef yaz.
            DatabaseManager.InitializeDatabase();
            Calistir("INSERT INTO Goals (YearMonth, Sira, Title, IsCompleted) "
                + "VALUES ('2026-06', 0, 'elle yazilan', 0);");

            // Sonra aynı ay için dosya koy ve bayrağı sıfırla ki aktarım
            // yeniden denensin.
            HedefDosyasi("hedefler_2026_06.json", "dosyadan|1");
            Calistir("DELETE FROM SchemaInfo WHERE Key='GoalsMigrated';");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, HedefSayisi("2026-06"),
                "O ay için kayıt varsa dosya yoksayılmalı.");
            Assert.AreEqual("elle yazilan", Metin("SELECT Title FROM Goals;"),
                "Var olan hedefin üzerine yazılmamalı.");
        }

        [TestMethod]
        public void IkinciCalistirmadaDegisiklikOlmaz()
        {
            HedefDosyasi("hedefler_2026_06.json", "sinav|0");

            DatabaseManager.InitializeDatabase();
            Assert.AreEqual(1, HedefSayisi("2026-06"),
                "kurgu geçerliliği: ilk aktarım çalışmalı.");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, HedefSayisi("2026-06"),
                "GoalsMigrated bayrağı ikinci aktarımı durdurmalı; "
                + "yoksa hedefler çiftlenir.");
            Assert.AreEqual("1",
                Metin("SELECT Value FROM SchemaInfo WHERE Key='GoalsMigrated';"));
        }

        [TestMethod]
        public void GecersizAdliDosyaAtlanirDigerleriAktarilir()
        {
            HedefDosyasi("hedefler_abc.json", "cop|0");
            File.WriteAllLines(Path.Combine(MirasKlasoru, "hedefler_2026_06.json"),
                new[] { "gecerli|0" });

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(1, Sayi("SELECT COUNT(*) FROM Goals;"),
                "Adı çözümlenemeyen dosya atlanmalı, diğeri aktarılmalı.");
            Assert.AreEqual("gecerli", Metin("SELECT Title FROM Goals;"));
        }

        [TestMethod]
        public void MirasKlasoruYoksaSessizceGecilir()
        {
            // TestTemeli miras klasörünü bilerek oluşturmuyor.
            Assert.IsFalse(Directory.Exists(MirasKlasoru),
                "kurgu geçerliliği: klasör olmamalı.");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual(0, Sayi("SELECT COUNT(*) FROM Goals;"));
            Assert.AreEqual("1",
                Metin("SELECT Value FROM SchemaInfo WHERE Key='GoalsMigrated';"),
                "Klasör yoksa da bayrak yazılmalı; her açılışta "
                + "yeniden denenmesin.");
        }

        // Üç dosyadan ortadaki okunamıyor. Eskiden bütün döngü tek bir
        // try/catch içindeydi ve HedefDosyasiniAktar'ın kendi koruması
        // yoktu: ilk hata kalan dosyaları iptal ediyor, GoalsMigrated ise
        // yine '1' yazılıyordu. Yani o ayların hedefleri sessizce ve
        // KALICI olarak kayboluyordu.
        //
        // İddia sıralamadan bağımsız: Directory.GetFiles'ın hangi sırayla
        // döndüğü garanti değil, ama okunabilir iki dosyanın ikisi de
        // aktarılmış olmalı.
        [TestMethod]
        public void OkunamayanDosyaDigerlerininAktariminiIptalEtmez()
        {
            HedefDosyasi("hedefler_2026_04.json", "nisan|0");
            HedefDosyasi("hedefler_2026_05.json", "mayis|0");
            HedefDosyasi("hedefler_2026_06.json", "haziran|0");

            string kilitli = Path.Combine(MirasKlasoru, "hedefler_2026_05.json");

            // FileShare.None: File.ReadAllLines bu dosyada IOException atar.
            using (FileStream tut = new FileStream(kilitli, FileMode.Open,
                    FileAccess.Read, FileShare.None))
            {
                DatabaseManager.InitializeDatabase();
            }

            Assert.AreEqual(1, HedefSayisi("2026-04"),
                "Nisan aktarılmalı.");
            Assert.AreEqual(1, HedefSayisi("2026-06"),
                "Haziran da aktarılmalı — okunamayan dosya kalanları "
                + "iptal etmemeli.");
            Assert.AreEqual(0, HedefSayisi("2026-05"),
                "Okunamayan dosyanın ayı boş kalmalı.");
        }

        // ── VERİTABANI DOSYASININ TAŞINMASI ──────────────────────

        [TestMethod]
        public void MirasVeritabaniVeriKlasorüneKopyalanir()
        {
            MirasKlasoruKur();
            string eski = Path.Combine(MirasKlasoru, "taskflow.db");
            Calistir(eski, "CREATE TABLE Isaret (Deger TEXT); "
                + "INSERT INTO Isaret (Deger) VALUES ('miras');");

            Assert.IsFalse(File.Exists(VeritabaniYolu),
                "kurgu geçerliliği: hedefte dosya olmamalı.");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("miras",
                Metin("SELECT Deger FROM Isaret;"),
                "Eski veritabanı kopyalanmalı; boş bir dosya "
                + "oluşturulmamalı.");
            Assert.IsTrue(File.Exists(eski),
                "Eskisi yerinde bırakılmalı — yedek olarak duruyor.");
        }

        [TestMethod]
        public void HedeftekiVeritabaninaDokunulmaz()
        {
            // Hedefte zaten veri varsa miras dosyası onu ezmemeli.
            Calistir(VeritabaniYolu, "CREATE TABLE Isaret (Deger TEXT); "
                + "INSERT INTO Isaret (Deger) VALUES ('mevcut');");

            MirasKlasoruKur();
            Calistir(Path.Combine(MirasKlasoru, "taskflow.db"),
                "CREATE TABLE Isaret (Deger TEXT); "
                + "INSERT INTO Isaret (Deger) VALUES ('miras');");

            DatabaseManager.InitializeDatabase();

            Assert.AreEqual("mevcut", Metin("SELECT Deger FROM Isaret;"),
                "Var olan veritabanının üzerine yazılmamalı.");
        }
    }
}

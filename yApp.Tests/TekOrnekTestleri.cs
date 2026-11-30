using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace yApp.Tests
{
    // Tek örnek koruması: aynı veritabanına bakan ikinci bir kopya
    // açılmamalı.
    //
    // İki süreç aynı SQLite dosyasına yazdığında eşzamanlı yazma
    // "database is locked" ile düşüyor (ölçüldü: 3,3 saniye sonra) ve
    // kullanıcıya hata kutusu olarak çıkıyor. Ayrıca iki pencere
    // birbirinin değişikliğini görmediği için birinde silinen görev
    // diğerinde ekranda kalıyor.
    //
    // Bu testler gerçek süreç başlatıyor, yani diğerlerinden yavaş.
    // Başka yolu yok: korumanın kendisi süreçler arası.
    //
    // Her test TestTemeli'nden gelen geçici klasörü kullanıyor;
    // kullanıcının gerçek veritabanına dokunulmuyor.
    [TestClass]
    public class TekOrnekTestleri : TestTemeli
    {
        private const int AcilmaSuresi = 20000;
        private const int KapanmaSuresi = 20000;

        // Test projesi yApp.exe'yi kendi çıktısına kopyalıyor.
        private static string YappExe()
        {
            string yol = typeof(yApp.Program).Assembly.Location;

            Assert.IsTrue(File.Exists(yol), "yApp.exe bulunamadı: " + yol);
            return yol;
        }

        private static Process Baslat(string veriKlasoru)
        {
            ProcessStartInfo ayar = new ProcessStartInfo(YappExe());
            ayar.UseShellExecute = false;
            ayar.EnvironmentVariables["YAPP_DATA_DIR"] = veriKlasoru;

            return Process.Start(ayar);
        }

        private static bool PencereBekle(Process surec, int sure)
        {
            Stopwatch kronometre = Stopwatch.StartNew();

            while (kronometre.ElapsedMilliseconds < sure)
            {
                surec.Refresh();
                if (surec.HasExited) return false;
                if (surec.MainWindowHandle != IntPtr.Zero) return true;

                System.Threading.Thread.Sleep(100);
            }

            return false;
        }

        private static void Oldur(Process surec)
        {
            try
            {
                if (surec != null && !surec.HasExited) surec.Kill();
            }
            catch (InvalidOperationException) { }
        }

        [TestMethod]
        public void AyniVeritabaninaIkinciKopyaAcilmiyor()
        {
            Process ilk = null;
            Process ikinci = null;

            try
            {
                ilk = Baslat(VeriKlasoru);
                Assert.IsTrue(PencereBekle(ilk, AcilmaSuresi),
                    "İlk kopya açılmadı.");

                ikinci = Baslat(VeriKlasoru);

                Assert.IsTrue(ikinci.WaitForExit(KapanmaSuresi),
                    "İkinci kopya kendiliğinden kapanmalıydı.");

                ilk.Refresh();
                Assert.IsFalse(ilk.HasExited,
                    "İlk kopya ayakta kalmalı; ikinci onu kapatmamalı.");
            }
            finally
            {
                Oldur(ikinci);
                Oldur(ilk);
            }
        }

        // Kilit veri klasörüne göre adlandırılıyor: başka bir klasöre
        // bakan kopyanın çakışacağı bir dosya yok, engellenmemeli.
        // Testler de bu sayede birbirini engellemiyor.
        [TestMethod]
        public void BaskaVeritabaninaBakanKopyaEngellenmiyor()
        {
            string ikinciKlasor = Path.Combine(Path.GetTempPath(),
                "yApp-tekornek-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(ikinciKlasor);

            Process ilk = null;
            Process ikinci = null;

            try
            {
                ilk = Baslat(VeriKlasoru);
                Assert.IsTrue(PencereBekle(ilk, AcilmaSuresi),
                    "İlk kopya açılmadı.");

                ikinci = Baslat(ikinciKlasor);
                Assert.IsTrue(PencereBekle(ikinci, AcilmaSuresi),
                    "Ayrı veritabanına bakan kopya da engellenmiş.");
            }
            finally
            {
                Oldur(ikinci);
                Oldur(ilk);

                try { Directory.Delete(ikinciKlasor, true); }
                catch (IOException) { }
            }
        }

        // Temiz kapanışta kilit bırakılmalı, yoksa uygulama bir daha
        // açılmaz.
        [TestMethod]
        public void KapanistanSonraYenidenAcilabiliyor()
        {
            Process ilk = null;
            Process sonra = null;

            try
            {
                ilk = Baslat(VeriKlasoru);
                Assert.IsTrue(PencereBekle(ilk, AcilmaSuresi),
                    "İlk kopya açılmadı.");

                ilk.CloseMainWindow();
                if (!ilk.WaitForExit(KapanmaSuresi))
                {
                    Oldur(ilk);
                    ilk.WaitForExit(KapanmaSuresi);
                }

                sonra = Baslat(VeriKlasoru);
                Assert.IsTrue(PencereBekle(sonra, AcilmaSuresi),
                    "Kapanıştan sonra açılamadı; kilit bırakılmamış.");
            }
            finally
            {
                Oldur(sonra);
                Oldur(ilk);
            }
        }
    }
}

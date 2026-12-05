using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using yApp.Database;
using yApp.Forms;
using yApp.Helpers;

namespace yApp
{
    internal static class Program
    {
        // Süreç boyunca tutulmalı: toplanırsa kilit düşer.
        private static Mutex tekOrnekKilidi;
        private static bool kilitBizde;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // En başta: yan dosyalar exe'nin içinde gömülü duruyor ve
            // SQLite'a dokunan hiçbir şeyden önce açılmaları gerekiyor.
            GomuluDosyalar.Hazirla();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Yakalanmamış hatalar .NET'in ham hata penceresi yerine
            // anlaşılır bir mesajla gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HataGoster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException +=
                (s, e) => HataGoster(e.ExceptionObject as Exception);

            // Aynı veritabanına bakan ikinci bir kopya açılmasın.
            if (!TekOrnekAl())
            {
                AcikPencereyiOneGetir();
                return;
            }

            try
            {
                if (!VeritabaniniHazirla()) return;

                Application.Run(new MainForm());
            }
            finally
            {
                KilidiBirak();
                tekOrnekKilidi.Dispose();
            }
        }

        // Yeniden başlatmadan önce çağrılır. Application.Restart yeni
        // süreci başlatıp sonra eskisinden çıkıyor; kilit bırakılmazsa
        // yeni kopya kendini "zaten çalışıyor" sanıp kapanır, yani yedek
        // geri yükleme uygulamayı yeniden başlatmak yerine kapatır.
        internal static void KilidiBirak()
        {
            if (!kilitBizde) return;

            kilitBizde = false;
            tekOrnekKilidi.ReleaseMutex();
        }

        // İki süreç aynı SQLite dosyasına yazdığında eşzamanlı yazma
        // "database is locked" ile düşüyor (ölçüldü: 3,3 saniye sonra) ve
        // kullanıcıya hata kutusu olarak çıkıyor. Ayrıca iki pencere
        // birbirinin değişikliğini görmediği için birinde silinen görev
        // diğerinde ekranda kalıyor.
        //
        // Kilit veri klasörüne göre adlandırılıyor: YAPP_DATA_DIR ile
        // başka bir klasöre bakan kopya engellenmez, çünkü onun
        // çakışacağı bir dosya yok. Testler de bu sayede etkilenmiyor.
        private static bool TekOrnekAl()
        {
            bool ilkOrnek;
            tekOrnekKilidi = new Mutex(true, KilitAdi(), out ilkOrnek);

            if (ilkOrnek)
            {
                kilitBizde = true;
                return true;
            }

            // Kilit başkasında. Normalde gerçekten ikinci bir kopyayız,
            // ama yeniden başlatma sırasında eski süreç kilidi bırakmak
            // üzere olabilir; KilidiBirak bunu önceden yapıyor, bu bekleme
            // yalnızca emniyet payı. Kısa tutuluyor: kilit gerçekten
            // başkasındayken kullanıcı pencerenin öne gelmesini bu kadar
            // bekliyor.
            try
            {
                if (tekOrnekKilidi.WaitOne(TimeSpan.FromSeconds(1)))
                {
                    kilitBizde = true;
                    return true;
                }
            }
            catch (AbandonedMutexException)
            {
                // Önceki kopya kilidi bırakmadan öldü; devralıyoruz.
                kilitBizde = true;
                return true;
            }

            return false;
        }

        private static string KilitAdi()
        {
            // Klasör yolu doğrudan ada konamıyor: ters bölü, Mutex
            // adlarında ayrılmış karakter. Yolun özeti kullanılıyor.
            using (SHA256 ozetleyici = SHA256.Create())
            {
                byte[] ozet = ozetleyici.ComputeHash(
                    Encoding.UTF8.GetBytes(
                        AppPaths.DataFolder.ToLowerInvariant()));

                return "yApp-" + BitConverter.ToString(ozet, 0, 8)
                    .Replace("-", "");
            }
        }

        // Zaten açık olan pencereyi öne getirir.
        //
        // Windows odak hırsızlığını engelleyebiliyor: SetForegroundWindow
        // çağıran süreç ön planda değilse başarısız oluyor. O durumda
        // görev çubuğu düğmesi yanıp sönüyor — kullanıcı çift tıklayıp
        // hiçbir şey olmadığını sanmasın. Burada kipli bir pencere
        // açılmıyor: ikinci kopya her hâlükârda çıkmalı, yoksa ekranda
        // beklemede duran bir süreç kalır.
        private static void AcikPencereyiOneGetir()
        {
            Process benim = Process.GetCurrentProcess();

            foreach (Process baska in
                     Process.GetProcessesByName(benim.ProcessName))
            {
                if (baska.Id == benim.Id) continue;

                IntPtr pencere = baska.MainWindowHandle;
                if (pencere == IntPtr.Zero) continue;

                if (IsIconic(pencere)) ShowWindow(pencere, SW_RESTORE);

                if (SetForegroundWindow(pencere)) return;

                DikkatCek(pencere);
                return;
            }
        }

        private static void DikkatCek(IntPtr pencere)
        {
            FLASHWINFO bilgi = new FLASHWINFO();
            bilgi.cbSize = (uint)Marshal.SizeOf(typeof(FLASHWINFO));
            bilgi.hwnd = pencere;
            bilgi.dwFlags = FLASHW_ALL | FLASHW_TIMERNOFG;
            bilgi.uCount = 3;
            bilgi.dwTimeout = 0;

            FlashWindowEx(ref bilgi);
        }

        private const int SW_RESTORE = 9;
        private const uint FLASHW_ALL = 3;
        private const uint FLASHW_TIMERNOFG = 12;

        [StructLayout(LayoutKind.Sequential)]
        private struct FLASHWINFO
        {
            public uint cbSize;
            public IntPtr hwnd;
            public uint dwFlags;
            public uint uCount;
            public uint dwTimeout;
        }

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr pencere);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr pencere, int komut);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr pencere);

        [DllImport("user32.dll")]
        private static extern bool FlashWindowEx(ref FLASHWINFO bilgi);

        // Veritabanı açılamazsa uygulamayı başlatmanın anlamı yok:
        // kullanıcıya nedenini söyleyip temiz çıkıyoruz.
        private static bool VeritabaniniHazirla()
        {
            try
            {
                DatabaseManager.InitializeDatabase();
                return true;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(ex.Message, "yApp cannot start",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "yApp could not prepare its database.\n\n" + ex.Message,
                    "yApp cannot start",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void HataGoster(Exception ex)
        {
            if (ex == null) return;

            // DatabaseException zaten kullanıcıya uygun bir metin taşıyor.
            bool veritabani = ex is DatabaseException;

            MessageBox.Show(
                veritabani
                    ? ex.Message
                    : "An unexpected error occurred.\n\n" + ex.Message,
                veritabani ? "Database error" : "yApp",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

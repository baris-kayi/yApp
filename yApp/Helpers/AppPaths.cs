using System;
using System.IO;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Kullanıcı verisinin nerede tutulacağını belirler.
    // Uygulama klasörü (bin\Debug) "Clean Solution" ile silinebildiği için
    // veritabanı %AppData%\yApp altında saklanır.
    internal static class AppPaths
    {
        private const string klasorAdi = "yApp";

        public static string DataFolder
        {
            get
            {
                string klasor = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    klasorAdi);

                if (!Directory.Exists(klasor))
                    Directory.CreateDirectory(klasor);

                return klasor;
            }
        }

        public static string DatabasePath
        {
            get { return Path.Combine(DataFolder, "taskflow.db"); }
        }

        // Eski sürümlerde veri uygulama klasöründeydi; taşıma için gerekli.
        public static string LegacyFolder
        {
            get { return Application.StartupPath; }
        }
    }
}

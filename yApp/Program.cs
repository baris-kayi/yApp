using System;
using System.Windows.Forms;
using yApp.Database;
using yApp.Forms;

namespace yApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Yakalanmamış hatalar .NET'in ham hata penceresi yerine
            // anlaşılır bir mesajla gösterilsin.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => HataGoster(e.Exception);
            AppDomain.CurrentDomain.UnhandledException +=
                (s, e) => HataGoster(e.ExceptionObject as Exception);

            if (!VeritabaniniHazirla()) return;

            Application.Run(new MainForm());
        }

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

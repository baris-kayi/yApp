using System;
using System.Drawing;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Pencere simgesi. Bütün formlar varsayılan WinForms simgesiyle
    // açılıyordu; simge artık ApplicationIcon ile exe'ye gömülü yapp.ico
    // dosyasından okunuyor ve bir kez okunup paylaşılıyor.
    internal static class AppIcon
    {
        private static Icon simge;
        private static bool okundu;

        public static void Uygula(Form form)
        {
            if (!okundu)
            {
                okundu = true;
                try
                {
                    simge = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
                catch (Exception ex)
                {
                    // Simge okunamazsa pencere varsayılanıyla açılsın,
                    // uygulamanın açılışı buna takılmasın.
                    System.Diagnostics.Debug.WriteLine(
                        "Simge okunamadı: " + ex.Message);
                }
            }

            if (simge != null) form.Icon = simge;
        }
    }
}

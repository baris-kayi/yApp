using System;
using System.Windows.Forms;
using yApp.Database;

namespace yApp.Helpers
{
    // Veritabanı işlemlerini arayüzden çağırmak için ince bir sarmalayıcı.
    //
    // İşlem başarısız olursa kullanıcıya nedenini gösterir ve false döner;
    // böylece çağıran form açık kalıp girilen veriyi koruyabilir. Önceden
    // hata doğrudan yukarı gidiyor, form kapanıyor ve yazılanlar kayboluyordu.
    internal static class DatabaseUi
    {
        public static bool Try(IWin32Window sahip, string aciklama, Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (DatabaseException ex)
            {
                MessageBox.Show(sahip,
                    aciklama + "\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}

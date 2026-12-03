using System;
using System.Globalization;
using yApp.Models;

namespace yApp.Helpers
{
    // Bir görevin zamanlamasına dair saf hesaplar: hangi güne düştüğü ve
    // kullanıcıya nasıl anlatıldığı.
    //
    // Önceden MainForm'un özel statik metotlarıydı ve yalnızca arayüz
    // üzerinden dolaylı sınanabiliyorlardı. Form durumuna hiç dokunmadıkları
    // için buraya alındı; artık doğrudan test edilebiliyorlar.
    //
    // Haftanın pazartesisini bulan hesap burada DEĞİL: o, hafta görünümünün
    // sözleşmesine bağlı ve MainForm'da kalıyor.
    internal static class GorevZamani
    {
        // Görevin takvimdeki yeri: tekrarlamayanda planlandığı gün,
        // tekrarlayanda başladığı gün.
        public static DateTime Gunu(yappItem gorev)
        {
            if (!gorev.IsRecurring && gorev.DueDate.HasValue)
                return gorev.DueDate.Value;

            if (gorev.StartDate.HasValue)
                return gorev.StartDate.Value;

            return DateTime.Today;
        }

        // Kartta ve arama satırında görünen "ne zaman" metni.
        public static string NeZaman(yappItem gorev, CultureInfo kultur)
        {
            if (!gorev.IsRecurring)
            {
                return gorev.DueDate.HasValue
                    ? gorev.DueDate.Value.ToString("ddd dd MMM yyyy", kultur)
                    : "No date";
            }

            string gunler = KisaGunler(gorev.RecurringPattern);
            string metin = "Every " + (gunler.Length == 0 ? "week" : gunler);

            if (gorev.EndDate.HasValue)
                metin += " until "
                    + gorev.EndDate.Value.ToString("dd MMM yyyy", kultur);

            return metin;
        }

        // Yedi gün seçiliyse tam adlar satıra sığmıyor.
        public static string KisaGunler(string desen)
        {
            if (string.IsNullOrEmpty(desen)) return "";

            string[] parcalar = desen.Split(',');
            for (int i = 0; i < parcalar.Length; i++)
            {
                string gun = parcalar[i].Trim();
                parcalar[i] = gun.Length > 3 ? gun.Substring(0, 3) : gun;
            }

            return string.Join(", ", parcalar);
        }
    }
}

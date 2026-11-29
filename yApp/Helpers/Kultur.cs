using System.Globalization;

namespace yApp.Helpers
{
    // Arayüzün biçimlendirme kültürü. Uygulamanın metinleri İngilizce,
    // tarihleri de İngilizce yazılıyor; biçimlendirme bu yüzden makinenin
    // bölge ayarına bırakılmıyor. Yedi yerde ayrı ayrı
    // new CultureInfo("en-US") kuruluyordu.
    //
    // GetCultureInfo, new CultureInfo'dan farklı olarak önbellekten salt
    // okunur bir örnek döndürüyor — paylaşılan bir statik için doğrusu bu.
    //
    // DİKKAT: bu değer yalnızca YÖNETİLEN biçimlendirmeyi etkiler.
    // DateTimePicker gibi yerli Win32 denetimleri Windows'un kullanıcı
    // yerelini kullanır ve ne bunu ne de CultureInfo.CurrentCulture'ı
    // görür. 2026-11-29'da ölçüldü: yönetilen kültür tr-TR iken aynı
    // tarih için Label "29 Kas 2026", DateTimePicker "29 Nov 2026"
    // yazıyor; fr-FR'de Label "29 nov. 2026", DateTimePicker yine
    // "29 Nov 2026". Bu yüzden Program.cs'te uygulama geneli kültür
    // ayarlamak stok denetimlerin biçimini düzeltmez — AddTaskForm'daki
    // bitiş tarihi seçicisi yerelden bağımsız sayısal biçim kullanıyor.
    //
    // Veritabanına yazılan tarihler bu kültürü değil
    // CultureInfo.InvariantCulture'ı kullanır (bkz. TaskService.GunMetni):
    // depodaki biçim gösterimden bağımsız kalmalı.
    internal static class Kultur
    {
        public static readonly CultureInfo Arayuz =
            CultureInfo.GetCultureInfo("en-US");
    }
}

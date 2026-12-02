using System;
using System.Drawing;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Pencere boyutları sabit yazılmış ve MinimumSize ile kilitlenmişti.
    // Ekran küçükse ya da Windows ölçeği %100'ün üstündeyse pencere ekrana
    // sığmıyor, FixedDialog olduğu için küçültülemiyor ve sağa yaslı
    // düğmelere (örneğin "+ Add Task") ulaşılamıyordu.
    //
    // 1440x900 bir ekranda %125 ölçek uygulamaya 1152x682 gösteriyor;
    // 1300x750 olan ana pencere oraya sığmıyor.
    internal static class FormOlcusu
    {
        // Sığmayan pencerede küçülmeye izin verilen alt sınır.
        // Mantıksal piksel; kullanılırken Olcek'ten geçiyor.
        private static readonly Size enKucuk = new Size(480, 400);

        // İstenen ölçüyü uygular. Ekrana sığıyorsa sabit boyut ve
        // FixedDialog; sığmıyorsa çalışma alanına kırpılır, pencere
        // yeniden boyutlandırılabilir olur ve içerik kaydırmayla
        // erişilebilir kalır.
        //
        // Verilen ölçü formun DIŞ boyutu değil İÇ alanı (ClientSize).
        // Önceden form.Size'a yazılıyordu; kenarlık ve başlık çubuğu bu
        // kurulumda 16x39 piksel yediği için yerleşim sandığından o kadar
        // az yer buluyordu ve sekiz formda 18 kontrol iç alanın dışına
        // taşıyordu. En görünür örnek: aylık plan formunun başlık kutusu
        // sağdan 46 piksel kesiliyordu. Yerleşim kodu zaten bu sayıları
        // kullanılabilir alan sayıyor, doğrusu ClientSize.
        // Verilen ölçü MANTIKSAL piksel (96 DPI varsayımı); burada aygıt
        // pikseline çevriliyor. Çalışma alanı zaten aygıt pikseli, o
        // yüzden karşılaştırma çeviriden SONRA yapılıyor.
        public static void Uygula(Form form, int genislik, int yukseklik)
        {
            Rectangle alan = CalismaAlani();

            Size istenen = Olcek.P(new Size(genislik, yukseklik));

            // Kenarlık payı kenarlık biçimine göre değişiyor; biçim önce
            // belirlenir, iç alan sonra yazılır.
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            Size pay = Pay(form);

            if (istenen.Width <= alan.Width - pay.Width
                && istenen.Height <= alan.Height - pay.Height)
            {
                form.ClientSize = istenen;
                form.MinimumSize = form.Size;
                return;
            }

            form.FormBorderStyle = FormBorderStyle.Sizable;
            pay = Pay(form);

            form.ClientSize = new Size(
                Math.Min(istenen.Width, alan.Width - pay.Width),
                Math.Min(istenen.Height, alan.Height - pay.Height));

            Size altSinir = Olcek.P(enKucuk);
            form.MinimumSize = new Size(
                Math.Min(altSinir.Width, form.Width),
                Math.Min(altSinir.Height, form.Height));
            form.AutoScroll = true;
        }

        // Kenarlık + başlık çubuğunun yediği yer. Boyuttan bağımsız.
        private static Size Pay(Form form)
        {
            return new Size(form.Width - form.ClientSize.Width,
                            form.Height - form.ClientSize.Height);
        }

        // Pencere imlecin bulunduğu ekranda açılıyor; ölçüyü de oradan al.
        private static Rectangle CalismaAlani()
        {
            try
            {
                return Screen.FromPoint(Cursor.Position).WorkingArea;
            }
            catch (Exception)
            {
                return Screen.PrimaryScreen.WorkingArea;
            }
        }
    }
}

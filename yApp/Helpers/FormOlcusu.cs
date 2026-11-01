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
        private static readonly Size enKucuk = new Size(480, 400);

        // İstenen boyutu uygular. Ekrana sığıyorsa eski davranış aynen
        // korunur: sabit boyut, FixedDialog. Sığmıyorsa çalışma alanına
        // kırpılır, pencere yeniden boyutlandırılabilir olur ve içerik
        // kaydırmayla erişilebilir kalır.
        public static void Uygula(Form form, int genislik, int yukseklik)
        {
            Rectangle alan = CalismaAlani();

            int g = Math.Min(genislik, alan.Width);
            int y = Math.Min(yukseklik, alan.Height);

            form.Size = new Size(g, y);

            if (g == genislik && y == yukseklik)
            {
                form.MinimumSize = new Size(genislik, yukseklik);
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                return;
            }

            form.MinimumSize = new Size(
                Math.Min(enKucuk.Width, g),
                Math.Min(enKucuk.Height, y));
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.AutoScroll = true;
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

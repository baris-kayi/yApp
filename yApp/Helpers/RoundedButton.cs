using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace yApp.Helpers
{
    // Yuvarlak köşeli buton. Önceden bu çizim kodu beş formda birebir
    // kopyalanmıştı ve her Paint çağrısında yeni GraphicsPath/Region
    // üretip bırakmadığı için GDI tanıtıcısı sızdırıyordu.
    // Burada bölge yalnızca boyut değiştiğinde yeniden hesaplanıyor.
    internal class RoundedButton : Button
    {
        // Mantıksal 16 piksel. Düğme ölçekle büyürken yarıçap sabit
        // kalsa köşeler oransız görünürdü. Dışarıdan ayarlanmıyor;
        // ayarlanacak olursa aygıt pikseli beklenir.
        private int koseYaricapi = Olcek.P(16);
        private Region mevcutBolge;

        public int CornerRadius
        {
            get { return koseYaricapi; }
            set
            {
                koseYaricapi = value;
                BolgeyiGuncelle();
                Invalidate();
            }
        }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;

            SetStyle(ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = KoseliYol(rect, koseYaricapi))
            using (SolidBrush zemin = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(zemin, path);
            }

            using (SolidBrush yazi = new SolidBrush(ForeColor))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(Text, Font, yazi, ClientRectangle, sf);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            BolgeyiGuncelle();
        }

        private void BolgeyiGuncelle()
        {
            if (Width <= 0 || Height <= 0) return;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = KoseliYol(rect, koseYaricapi))
            {
                Region eski = mevcutBolge;
                mevcutBolge = new Region(path);
                Region = mevcutBolge;

                if (eski != null) eski.Dispose();
            }
        }

        private static GraphicsPath KoseliYol(Rectangle rect, int r)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseAllFigures();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && mevcutBolge != null)
            {
                mevcutBolge.Dispose();
                mevcutBolge = null;
            }
            base.Dispose(disposing);
        }
    }
}

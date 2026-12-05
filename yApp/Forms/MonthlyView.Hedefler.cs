using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Database;
using yApp.Services;
using static yApp.Services.MonthlyTaskService;

namespace yApp.Forms
{
    // Sağ panel: ayın hedefleri. Not kağıdı görünümünde satırlar;
    // odak değiştikçe kaydediliyor.
    public partial class MonthlyView : Form
    {
        private void BuildRightPanel()
        {
            SagKenarGolgesi();
            HedefBasligi();

            // ── KAYDIRILAN ALAN ──────────────────────
            Panel scrollPanel = new Panel();
            scrollPanel.Location = Olcek.P(new Point(10, 96));
            scrollPanel.Size = new Size(rightPanel.Width - Olcek.P(20), rightPanel.Height - Olcek.P(106));
            scrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            scrollPanel.BackColor = Theme.NotePaper;
            scrollPanel.AutoScroll = true;
            rightPanel.Controls.Add(scrollPanel);

            // ── İÇ PANEL (satırlar buraya eklenecek) ──
            Panel icPanel = new Panel();
            icPanel.Location = Olcek.P(new Point(0, 0));
            icPanel.Width = scrollPanel.Width - Olcek.P(20);
            icPanel.BackColor = Theme.NotePaper;
            icPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            scrollPanel.Controls.Add(icPanel);

            HedefSatirlariniKur(icPanel);
        }

        // Sol kenardaki yumuşak gölge: sağ panelin kağıt görünümünü
        // sol panelden ayırıyor.
        private void SagKenarGolgesi()
        {
            Panel golgePanel = new Panel();
            golgePanel.Location = Olcek.P(new Point(0, 0));
            golgePanel.Size = new Size(Olcek.P(18), rightPanel.Height);
            golgePanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            golgePanel.BackColor = Color.Transparent;
            rightPanel.Controls.Add(golgePanel);

            golgePanel.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                        Olcek.P(new Point(0, 0)),
                        new Point(golgePanel.Width, 0),
                        Theme.Golge,
                        Color.Transparent))
                {
                    e.Graphics.FillRectangle(brush, golgePanel.ClientRectangle);
                }
            };
        }

        // Başlık, ayın adı ve üstteki ayırıcı çizgi.
        private void HedefBasligi()
        {
            Label lblBaslik = new Label();
            lblBaslik.Text = "Monthly Goals / Plans";
            lblBaslik.Font = Yazi.Gosterim;
            lblBaslik.ForeColor = Theme.MonthlyInk;
            lblBaslik.Location = Olcek.P(new Point(150, 15));
            lblBaslik.AutoSize = true;
            rightPanel.Controls.Add(lblBaslik);

            // Ay adı ve iki ok tek hapta. Eskiden oklar panelin iki
            // ucuna dağılmıştı (x=20 ve x=510), ay adı ortadaydı.
            Gezinme hap = new Gezinme(new Size(200, 26), 34, 34);
            hap.Location = new Point(
                (rightPanel.Width - hap.Width) / 2, Olcek.P(42));
            hap.Anchor = AnchorStyles.Top;
            hap.BackColor = Theme.MonthlyDay;
            hap.Geri += (s, e) => AyDegistir(-1);
            hap.Ileri += (s, e) => AyDegistir(1);

            Label lblAltBaslik = hap.Etiket;
            lblAltBaslik.Text = gosterilenAy.ToString("MMMM yyyy",
                Kultur.Arayuz).ToUpper();
            lblAltBaslik.Font = Yazi.GosterimAlt;
            lblAltBaslik.ForeColor = Theme.NoteSubInk; // Mürekkep rengi tonu
            rightPanel.Controls.Add(hap);

            Panel ustCizgi = new Panel();
            // Hap 42..76 aralığını kaplıyor; çizgi 72'deyken tam
            // içinden geçiyordu.
            ustCizgi.Location = Olcek.P(new Point(15, 86));
            ustCizgi.Size = new Size(rightPanel.Width - Olcek.P(30), Olcek.P(1));
            ustCizgi.BackColor = Theme.MonthlyBorder;
            rightPanel.Controls.Add(ustCizgi);
        }

        // Kayıtlı hedefleri okuyup satırları kurar.
        private void HedefSatirlariniKur(Panel icPanel)
        {
            aktifYearMonth = gosterilenAy.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            hedefSatirlari.Clear();

            // Hedefler okunamadıysa satır kurulmuyor. Kurulsaydı boş satırlar
            // odak değişiminde kaydedilip kayıtlı hedeflerin üzerine yazardı.
            if (aylikHedefler == null)
            {
                Label lblOkunamadi = new Label();
                lblOkunamadi.Text = "Your monthly goals could not be loaded.\r\n"
                    + "Nothing was changed — close this window and try again.";
                lblOkunamadi.Font = Yazi.Govde;
                lblOkunamadi.ForeColor = Theme.MonthlySubText;
                lblOkunamadi.Location = Olcek.P(new Point(20, 20));
                lblOkunamadi.AutoSize = true;
                icPanel.Controls.Add(lblOkunamadi);
                icPanel.Height = Olcek.P(80);
                return;
            }

            List<GoalService.GoalItem> kayitliHedefler = aylikHedefler;

            // 15 satır başlangıç
            int satirSayisi = Math.Max(15, kayitliHedefler.Count + 1);
            int satirYuksekligi = Olcek.P(38);

            for (int i = 0; i < satirSayisi; i++)
            {
                string metin = i < kayitliHedefler.Count ? kayitliHedefler[i].Title : "";
                bool tamamlandi = i < kayitliHedefler.Count && kayitliHedefler[i].IsCompleted;
                SatirEkle(icPanel, i, metin, tamamlandi, satirYuksekligi);
            }

            // İç panel yüksekliğini ayarla
            icPanel.Height = satirSayisi * satirYuksekligi + Olcek.P(10);
        }

        // SatirEkle bilerek bölünmedi. Tek bir satırı kuran tutarlı bir
        // metot ve içinde sıraya bağlı bir ayrıntı var: TextBox'ın Font'u
        // Size'dan SONRA atanıyor ve tek satırlı TextBox'ta font yüksekliği
        // Size'ı eziyor — yani tamamlanmış hedefin yüksekliği fonttan,
        // tamamlanmamışın Size'dan geliyor. Ayırmak bu sırayı bozma riski
        // taşıyor ve tamamlanmış hedef yolu piksel düzeneğinde kapsanmıyor
        // (tohum veride hedef yok), yani doğrulanamazdı.

        private void SatirEkle(Panel icPanel, int index, string metin, bool tamamlandi, int satirYuksekligi)
        {
            int satirY = index * satirYuksekligi;

            // Alt çizgi
            Panel altCizgi = new Panel();
            altCizgi.Location = new Point(0, satirY + satirYuksekligi - Olcek.P(1));
            altCizgi.Size = new Size(icPanel.Width, Olcek.P(1));
            altCizgi.BackColor = Theme.NoteLine;
            altCizgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(altCizgi);

            // Satır numarası
            Label lblNo = new Label();
            lblNo.Text = (index + 1).ToString();
            lblNo.Font = Yazi.Mikro;
            lblNo.ForeColor = Theme.NoteLine;
            lblNo.Size = new Size(Olcek.P(25), satirYuksekligi - Olcek.P(2));
            lblNo.Location = new Point(Olcek.P(5), satirY + Olcek.P(2));
            lblNo.TextAlign = ContentAlignment.MiddleCenter;
            icPanel.Controls.Add(lblNo);

            // Hedef yazı kutusu
            TextBox txtHedef = new TextBox();
            txtHedef.Font = Yazi.Govde;
            txtHedef.Location = new Point(Olcek.P(35), satirY + Olcek.P(6));
            txtHedef.Size = new Size(icPanel.Width - Olcek.P(75), Olcek.P(24));
            txtHedef.BorderStyle = BorderStyle.None;
            txtHedef.BackColor = Theme.NotePaper;
            txtHedef.ForeColor = tamamlandi
                ? Theme.NoteDone
                : Theme.NoteInk;
            txtHedef.Text = metin;
            txtHedef.ReadOnly = tamamlandi;
            txtHedef.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            icPanel.Controls.Add(txtHedef);

            // Uygulama açılışında üstü çizili efekti uygula
            if (tamamlandi)
            {
                txtHedef.Font = Yazi.GovdeCizili;
                txtHedef.ForeColor = Theme.NoteDone;
            }
            else
            {
                txtHedef.Font = Yazi.Govde;
                txtHedef.ForeColor = Theme.NoteInk;
            }

            // Tik kutucuğu
            CheckBox chkTamamla = new CheckBox();
            chkTamamla.Size = Olcek.P(new Size(20, 20));
            chkTamamla.Location = new Point(icPanel.Width - Olcek.P(30), satirY + Olcek.P(9));
            chkTamamla.Checked = tamamlandi;
            chkTamamla.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            icPanel.Controls.Add(chkTamamla);

            HedefSatiri satir = new HedefSatiri();
            satir.Metin = txtHedef;
            satir.Tamamlandi = chkTamamla;
            hedefSatirlari.Add(satir);

            // Tik işaretlenince
            chkTamamla.CheckedChanged += (s, e) =>
            {
                bool isChecked = chkTamamla.Checked;
                txtHedef.ForeColor = isChecked
                    ? Theme.NoteDone
                    : Theme.NoteInk;
                txtHedef.ReadOnly = isChecked;

                if (isChecked)
                {
                    // Üstü çizili efekt için font güncelle
                    txtHedef.Font = Yazi.GovdeCizili;
                }
                else
                {
                    txtHedef.Font = Yazi.Govde;
                }

                HedefleriKaydet();
            };

            // Son satıra yazılınca yeni satır ekle
            txtHedef.TextChanged += (s, e) =>
            {
                // Bu son satır mı?
                if (index == hedefSatirlari.Count - 1
                    && !string.IsNullOrEmpty(txtHedef.Text))
                {
                    SatirEkle(icPanel, index + 1, "", false, satirYuksekligi);
                    icPanel.Height += satirYuksekligi;

                    // ScrollPanel'i yeni yüksekliği tanıması için yenile
                    Panel scrollPanel = icPanel.Parent as Panel;
                    if (scrollPanel != null)
                    {
                        scrollPanel.AutoScrollMinSize = new Size(0, icPanel.Height);
                        scrollPanel.Invalidate();
                    }
                }
            };

            // Kayıt her tuş vuruşunda değil, satırdan çıkılınca yapılır.
            txtHedef.Leave += (s, e) => HedefleriKaydet();
        }

        // sessiz: form kapanırken kullanılıyor — orada hata mesajı yerine
        // "yine de kapatılsın mı?" sorusu soruluyor, iki pencere üst üste gelmesin.
        private bool HedefleriKaydet(bool sessiz = false)
        {
            if (string.IsNullOrEmpty(aktifYearMonth) || hedefSatirlari.Count == 0)
                return true;

            List<GoalService.GoalItem> hedefler = new List<GoalService.GoalItem>();
            foreach (HedefSatiri satir in hedefSatirlari)
            {
                GoalService.GoalItem item = new GoalService.GoalItem();
                item.Title = satir.Metin.Text;
                item.IsCompleted = satir.Tamamlandi.Checked;
                hedefler.Add(item);
            }

            if (sessiz)
            {
                try
                {
                    GoalService.SaveGoals(aktifYearMonth, hedefler);
                    return true;
                }
                catch (DatabaseException)
                {
                    return false;
                }
            }

            return DatabaseUi.Try(this, "Your monthly goals could not be saved.",
                () => GoalService.SaveGoals(aktifYearMonth, hedefler));
        }
    }
}

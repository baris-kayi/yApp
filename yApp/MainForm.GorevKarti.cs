using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    // Gün kolonundaki görev kartı: başlık, açıklama ve üç düğme
    // (düzenle / tamamla / sil).
    public partial class MainForm : Form
    {
        // gun: kartın gösterildiği gün. Tekrarlayan görevlerde tamamlanma
        // kaydı göreve değil, göreve + güne bağlı olduğu için gerekli.
        private Panel CreateDayTaskCard(yappItem gorev, DateTime gun, int genislik)
        {
            Color cardBg = gorev.IsCompleted
                ? Theme.DoneCard
                : Theme.Surface;
            Color textColor = gorev.IsCompleted
                ? Theme.TaskSubText
                : Theme.Text;
            Color accentColor = gorev.IsCompleted
                ? Theme.DoneAccent
                : Theme.TaskAccent;

            Panel kart = new Panel();
            kart.Size = new Size(genislik, Olcek.P(80));
            kart.BackColor = cardBg;
            kart.Margin = new Padding(Olcek.P(4));

            // Kart gölge efekti
            kart.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Theme.Border, 1))
                    e.Graphics.DrawRectangle(pen, 0, 0,
                        kart.Width - 1, kart.Height - 1);
            };

            // Sol renkli şerit
            Panel solSerit = new Panel();
            solSerit.Size = Olcek.P(new Size(4, 80));
            solSerit.Location = Olcek.P(new Point(0, 0));
            solSerit.BackColor = gorev.IsCompleted
                ? Theme.DoneAccent
                : Theme.TaskAccent;
            kart.Controls.Add(solSerit);

            // Görev başlığı
            Label lblBaslik = new Label();
            lblBaslik.Text = gorev.Title;
            lblBaslik.Font = gorev.IsCompleted ? Yazi.GovdeCizili : Yazi.Govde;
            lblBaslik.ForeColor = textColor;
            lblBaslik.Location = Olcek.P(new Point(14, 8));
            lblBaslik.Size = new Size(genislik - Olcek.P(24), Olcek.P(20));
            Kirpma.Isaretle(ipucu, lblBaslik, gorev.Title);
            kart.Controls.Add(lblBaslik);

            // Açıklama
            if (!string.IsNullOrEmpty(gorev.Description))
            {
                Label lblDesc = new Label();
                lblDesc.Text = gorev.Description;
                lblDesc.Font = Yazi.Kucuk;
                lblDesc.ForeColor = Theme.TaskSubText;
                lblDesc.Location = Olcek.P(new Point(14, 29));
                lblDesc.Size = new Size(genislik - Olcek.P(24), Olcek.P(16));
                Kirpma.Isaretle(ipucu, lblDesc, gorev.Description);
                kart.Controls.Add(lblDesc);
            }

            // Üç düğme kartın sağ kenarına yaslanır: kolon genişliği
            // değiştiğinde dışarı taşmasınlar. 28x24, aralarında 4px —
            // önceki 25x20 rahat tıklama hedefinin altındaydı.
            //
            // Üç düğme işlev sırasına göre renk ayrışır: düzenle sessiz,
            // tamamla birincil, sil kırmızı. Tamamla turuncu olduğunda
            // silme düğmesiyle karışıyordu — ikisi de sıcak renkti ve
            // yan yana duruyorlardı.

            // Zemin Theme.Card idi; kart da beyazlayınca düğme kartın
            // içinde kayboluyordu. Artık zemin rengi: beyaz kartın
            // üstünde açık gri bir yonga olarak okunuyor.
            kart.Controls.Add(KartDugmesi("✎", Yazi.KucukKalin, 2,
                Theme.Canvas, Theme.Text, genislik,
                (s, e) =>
                {
                    using (AddTaskForm form = new AddTaskForm(gorev))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                            GorunumuCiz();
                    }
                }));

            // Tamamlanmış görevde bu düğme geri almaya dönüşüyor ve
            // kırmızıydı: silme düğmesinin yanında iki kırmızı düğme
            // oluyordu. Durumu zaten kartın kendisi (soluk zemin, üstü
            // çizili başlık) ve simge (✔ / ↩) anlatıyor.
            kart.Controls.Add(KartDugmesi(gorev.IsCompleted ? "↩" : "✔",
                Yazi.KucukKalin, 1, Theme.Accent, Color.White, genislik,
                (s, e) =>
                {
                    bool tamam = DatabaseUi.Try(this, "The task could not be updated.",
                        () =>
                        {
                            if (gorev.IsCompleted)
                                TaskService.UncompleteTask(gorev.Id, gun);
                            else
                                TaskService.CompleteTask(gorev.Id, gun);
                        });

                    if (tamam) GorunumuCiz();
                }));

            kart.Controls.Add(KartDugmesi("✕", Yazi.Kucuk, 0,
                Theme.Danger, Color.White, genislik,
                (s, e) =>
                {
                    DialogResult sonuc = MessageBox.Show(
                        gorev.IsRecurring
                            ? "Delete this repeating task?"
                              + "\n\nIt will be removed from every day "
                              + "it repeats on."
                            : "Delete this task?",
                        "Confirm",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (sonuc == DialogResult.Yes
                        && DatabaseUi.Try(this, "The task could not be deleted.",
                            () => TaskService.DeleteTask(gorev.Id)))
                    {
                        GorunumuCiz();
                    }
                }));

            return kart;
        }

        // Kart düğmesi. Üç düğme altı özelliği birebir aynı yazıyordu;
        // ölçü ve aralık artık tek yerde.
        //
        // sagdanKacinci: 0 = en sağdaki düğme, sola doğru artar.
        // genislik kartın genişliği ve çalışma anında kolon genişliğinden
        // hesaplanıyor, yani ZATEN aygıt pikseli — ölçeklenmemeli.
        private Button KartDugmesi(string yazi, Font font, int sagdanKacinci,
            Color zemin, Color yaziRengi, int genislik, EventHandler tiklama)
        {
            int dugmeAdim = Olcek.P(32);
            int dugmeSag = genislik - dugmeAdim;

            Button btn = new Button();
            btn.Text = yazi;
            btn.Font = font;
            btn.Size = Olcek.P(new Size(28, 24));
            btn.Location = new Point(
                dugmeSag - dugmeAdim * sagdanKacinci, Olcek.P(50));
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = zemin;
            btn.ForeColor = yaziRengi;
            btn.Cursor = Cursors.Hand;
            btn.Click += tiklama;
            return btn;
        }
    }
}

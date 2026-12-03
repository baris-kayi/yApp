using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using yApp.Database;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    // Veri yedekleme ve geri yükleme düğmelerinin akışı.
    // İşin kendisi Database/BackupManager'da; burada yalnızca dosya
    // pencereleri, onay ve yeniden başlatma var.
    public partial class ProfileForm : Form
    {
        private void BtnYedekle_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog kutu = new SaveFileDialog())
            {
                kutu.Title = "Back up yApp data";
                kutu.Filter = "yApp backup (*.db)|*.db";
                kutu.FileName = BackupManager.OnerilenDosyaAdi();

                if (kutu.ShowDialog(this) != DialogResult.OK) return;

                if (DatabaseUi.Try(this, "The backup could not be saved.",
                        () => BackupManager.Yedekle(kutu.FileName)))
                {
                    MessageBox.Show(this,
                        "Your data was backed up.\n\n" + kutu.FileName,
                        "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnGeriYukle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog kutu = new OpenFileDialog())
            {
                kutu.Title = "Restore yApp data";
                kutu.Filter = "yApp backup (*.db)|*.db";

                if (kutu.ShowDialog(this) != DialogResult.OK) return;

                DialogResult cevap = MessageBox.Show(this,
                    "Replace your current data with this backup?\n\n"
                    + "Anything saved since the backup will be lost. A copy of "
                    + "the current data is kept in the backups folder.",
                    "Confirm restore",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (cevap != DialogResult.Yes) return;

                if (!DatabaseUi.Try(this, "The backup could not be restored.",
                        () => BackupManager.GeriYukle(kutu.FileName)))
                    return;

                // Açık pencereler eski veriyi gösteriyor; temiz başlangıç
                // için uygulama yeniden başlatılıyor.
                MessageBox.Show(this,
                    "Your data was restored.\n\nyApp will restart now.",
                    "Restore", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tek örnek kilidi bırakılmazsa yeniden başlayan kopya
                // kendini "zaten çalışıyor" sanıp kapanır.
                Program.KilidiBirak();
                Application.Restart();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    // Pencerenin kurulumu: başlık, sol taraf (görev bilgileri), sağ
    // taraf (takvim ve bitiş günü) ve alt düğmeler.
    //
    // Bütün koordinatlar mantıksal piksel; yardımcılar Olcek.P'yi kendi
    // içinde uyguluyor, çağıranlar literal veriyor.
    public partial class AddTaskForm : Form
    {
        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Task";
            FormOlcusu.Uygula(this, 560, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Background;

            Baslik();
            GorevBilgileri();
            Panel sagPanel = TakvimBolumu();
            BitisGunu(sagPanel);
            AltButonlar();

            this.ResumeLayout();
        }

        // ── HEADER ───────────────────────────────────────────────

        private void Baslik()
        {
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(50);
            headerPanel.BackColor = Theme.Header;
            this.Controls.Add(headerPanel);

            lblHeader = new Label();
            lblHeader.Text = "Add New Task";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 12));
            headerPanel.Controls.Add(lblHeader);
        }

        // ── SOL KISIM — GÖREV BİLGİLERİ ──────────────────────────

        private void GorevBilgileri()
        {
            Panel solPanel = new Panel();
            solPanel.Location = Olcek.P(new Point(0, 55));
            solPanel.Size = Olcek.P(new Size(280, 480));
            solPanel.BackColor = Theme.Background;
            this.Controls.Add(solPanel);

            // Görev adı
            AlanEtiketi(solPanel, "TASK NAME", 20, 15);

            txtTitle = new TextBox();
            txtTitle.Font = Yazi.Govde;
            txtTitle.Location = Olcek.P(new Point(20, 33));
            txtTitle.Size = Olcek.P(new Size(240, 24));
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Background;
            txtTitle.ForeColor = Theme.Text;
            solPanel.Controls.Add(txtTitle);

            AltCizgi(solPanel, 58, Theme.Accent);

            // Açıklama
            AlanEtiketi(solPanel, "DESCRIPTION", 20, 75);

            txtDescription = new TextBox();
            txtDescription.Font = Yazi.Govde;
            txtDescription.Location = Olcek.P(new Point(20, 93));
            txtDescription.Size = Olcek.P(new Size(240, 60));
            txtDescription.Multiline = true;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.BackColor = Theme.Background;
            txtDescription.ForeColor = Theme.Text;
            solPanel.Controls.Add(txtDescription);

            AltCizgi(solPanel, 155, Theme.Border);

            // Tekrarlayan görev checkbox
            chkIsRecurring = new CheckBox();
            chkIsRecurring.Text = "Recurring Task";
            chkIsRecurring.Font = Yazi.KucukKalin;
            chkIsRecurring.ForeColor = Theme.Text;
            chkIsRecurring.BackColor = Theme.Background;
            chkIsRecurring.Location = Olcek.P(new Point(20, 175));
            chkIsRecurring.Size = Olcek.P(new Size(150, 24));
            chkIsRecurring.CheckedChanged += ChkIsRecurring_CheckedChanged;
            solPanel.Controls.Add(chkIsRecurring);

            // Tekrarlayan günler — sol panelin altında. Tekrarlama
            // işaretlenene kadar gizli.
            lblRecurringDays = AlanEtiketi(solPanel, "SELECT DAYS", 20, 210);
            lblRecurringDays.Visible = false;

            clbRecurringDays = new CheckedListBox();
            clbRecurringDays.Font = Yazi.Kucuk;
            clbRecurringDays.Location = Olcek.P(new Point(20, 228));
            clbRecurringDays.Size = Olcek.P(new Size(240, 200));
            clbRecurringDays.BorderStyle = BorderStyle.None;
            clbRecurringDays.BackColor = Theme.Background;
            clbRecurringDays.ForeColor = Theme.Text;
            clbRecurringDays.CheckOnClick = true;
            clbRecurringDays.Items.AddRange(new object[]
            {
                "Every Day",
                "Monday", "Tuesday", "Wednesday",
                "Thursday", "Friday", "Saturday", "Sunday"
            });
            clbRecurringDays.Visible = false;
            clbRecurringDays.ItemCheck += ClbRecurringDays_ItemCheck;
            solPanel.Controls.Add(clbRecurringDays);
        }

        // ── SAĞ KISIM — TAKVİM ───────────────────────────────────

        private Panel TakvimBolumu()
        {
            Panel sagPanel = new Panel();
            sagPanel.Location = Olcek.P(new Point(275, 55));
            sagPanel.Size = Olcek.P(new Size(280, 480));
            sagPanel.BackColor = Theme.Background;
            this.Controls.Add(sagPanel);

            // Seçilen gün göstergesi. Tekrarlama açılınca etiketi
            // "STARTS ON"a dönüyor (bkz. ChkIsRecurring_CheckedChanged).
            lblTakvim = AlanEtiketi(sagPanel, "SELECT DATE", 5, 15);

            lblSecilenGun = new Label();
            lblSecilenGun.Text = DateTime.Today.ToString("dd MMM yyyy",
                Kultur.Arayuz);
            lblSecilenGun.Font = Yazi.KucukKalin;
            lblSecilenGun.ForeColor = Theme.Header;
            lblSecilenGun.Location = Olcek.P(new Point(5, 30));
            lblSecilenGun.AutoSize = true;
            sagPanel.Controls.Add(lblSecilenGun);

            // Takvim paneli
            pnlCalendar = new Panel();
            pnlCalendar.Location = Olcek.P(new Point(0, 55));
            pnlCalendar.Size = Olcek.P(new Size(275, 250));
            pnlCalendar.BackColor = Theme.Background;
            sagPanel.Controls.Add(pnlCalendar);

            BuildCalendar();

            return sagPanel;
        }

        // ── BİTİŞ GÜNÜ (yalnızca tekrarlayan görevde) ────────────

        // Takvimde seçilen gün tekrarlayan görevde başlangıç sayılıyor.
        // Bitiş isteğe bağlı; boş bırakılırsa görev süresiz tekrarlar.
        private void BitisGunu(Panel sagPanel)
        {
            chkBitis = new CheckBox();
            chkBitis.Text = "Ends on";
            chkBitis.Font = Yazi.KucukKalin;
            chkBitis.ForeColor = Theme.Text;
            chkBitis.BackColor = Theme.Background;
            chkBitis.Location = Olcek.P(new Point(5, 325));
            chkBitis.Size = Olcek.P(new Size(85, 24));
            chkBitis.Visible = false;
            chkBitis.CheckedChanged += (s, e) => dtpBitis.Enabled = chkBitis.Checked;
            sagPanel.Controls.Add(chkBitis);

            dtpBitis = new DateTimePicker();
            dtpBitis.Font = Yazi.Kucuk;
            // Biçim bilerek sayısal: DateTimePicker yerli bir Win32
            // denetimi ve ay adlarını Windows'un kullanıcı yerelinden
            // alıyor. Ne Kultur.Arayuz'u ne de CultureInfo.CurrentCulture'ı
            // görüyor — 2026-11-29'da ölçüldü: yönetilen kültür tr-TR iken
            // aynı tarih için Label "29 Kas 2026", bu denetim "29 Nov 2026"
            // yazıyor. Yani "dd MMM yyyy" verilse bölgesi Türkçe olan bir
            // makinede "29 Kas 2026" çıkar ve formun geri kalanındaki
            // İngilizce tarihlerle uyuşmaz. Sayısal biçim her yerde aynı.
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.CustomFormat = "dd.MM.yyyy";
            dtpBitis.Location = Olcek.P(new Point(95, 325));
            dtpBitis.Size = Olcek.P(new Size(170, 24));
            dtpBitis.Value = DateTime.Today.AddMonths(3);
            dtpBitis.Enabled = false;
            dtpBitis.Visible = false;
            sagPanel.Controls.Add(dtpBitis);
        }

        // ── AYIRICI VE ALT BUTONLAR ──────────────────────────────

        private void AltButonlar()
        {
            Panel ayirici = new Panel();
            ayirici.Location = Olcek.P(new Point(272, 55));
            ayirici.Size = Olcek.P(new Size(1, 510));
            ayirici.BackColor = Theme.Border;
            this.Controls.Add(ayirici);

            Panel altPanel = new Panel();
            altPanel.Location = Olcek.P(new Point(0, 565));
            altPanel.Size = Olcek.P(new Size(560, 55));
            altPanel.BackColor = Theme.Card;
            this.Controls.Add(altPanel);

            // Cancel butonu
            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = Yazi.Kucuk;
            btnCancel.Size = Olcek.P(new Size(90, 32));
            btnCancel.Location = Olcek.P(new Point(15, 11));
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Theme.Card;
            btnCancel.ForeColor = Theme.SubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            // Add Task butonu
            btnSave = new RoundedButton();
            btnSave.Text = "Add Task";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(120, 36));
            btnSave.Location = Olcek.P(new Point(425, 9));
            btnSave.BackColor = Theme.Header;
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        // ── KÜÇÜK PARÇALAR ───────────────────────────────────────

        // Alanların üstündeki küçük büyük-harfli etiket. Dört yerde
        // birebir aynıydı; ikisi alanda tutulduğu için etiket
        // döndürülüyor.
        private Label AlanEtiketi(Panel kap, string metin, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Font = Yazi.Etiket;
            lbl.ForeColor = Theme.SubText;
            lbl.Location = Olcek.P(new Point(x, y));
            lbl.AutoSize = true;
            kap.Controls.Add(lbl);
            return lbl;
        }

        // Metin kutusunun altındaki ince çizgi. Görev adında vurgulu
        // (Accent), açıklamada sessiz (Border).
        private void AltCizgi(Panel kap, int y, Color renk)
        {
            Panel cizgi = new Panel();
            cizgi.Location = Olcek.P(new Point(20, y));
            cizgi.Size = Olcek.P(new Size(240, 1));
            cizgi.BackColor = renk;
            kap.Controls.Add(cizgi);
        }
    }
}

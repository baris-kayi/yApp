using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using yApp.Helpers;
using yApp.Models;
using yApp.Services;

namespace yApp.Forms
{
    public partial class AddBookForm : Form
    {

        private TextBox txtTitle;
        private TextBox txtAuthor;
        private ComboBox cmbStatus;
        private ComboBox cmbRating;
        private int yil;
        public AddBookForm(int yil)
        {
            InitializeComponent();
            this.yil = yil;
            BuildUI();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            AppIcon.Uygula(this);
            this.Text = "Add Book";
            FormOlcusu.Uygula(this, 420, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Canvas;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = Olcek.P(50);
            headerPanel.BackColor = Theme.HeaderBar;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "📚  Add New Book";
            lblHeader.Font = Yazi.Baslik;
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = Olcek.P(new Point(20, 12));
            headerPanel.Controls.Add(lblHeader);

            // ── KİTAP ADI ────────────────────────────
            Label lblTitleSmall = new Label();
            lblTitleSmall.Text = "BOOK TITLE";
            lblTitleSmall.Font = Yazi.Etiket;
            lblTitleSmall.ForeColor = Theme.SubText;
            lblTitleSmall.Location = Olcek.P(new Point(25, 70));
            lblTitleSmall.AutoSize = true;
            this.Controls.Add(lblTitleSmall);

            txtTitle = new TextBox();
            txtTitle.Font = Yazi.Giris;
            txtTitle.Location = Olcek.P(new Point(25, 88));
            txtTitle.Size = Olcek.P(new Size(360, 28));
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.BackColor = Theme.Canvas;
            txtTitle.ForeColor = Theme.Text;
            this.Controls.Add(txtTitle);

            Panel titleCizgi = new Panel();
            titleCizgi.Location = Olcek.P(new Point(25, 118));
            titleCizgi.Size = Olcek.P(new Size(360, 1));
            titleCizgi.BackColor = Theme.Accent;
            this.Controls.Add(titleCizgi);

            // ── YAZAR ────────────────────────────────
            Label lblAuthorSmall = new Label();
            lblAuthorSmall.Text = "AUTHOR";
            lblAuthorSmall.Font = Yazi.Etiket;
            lblAuthorSmall.ForeColor = Theme.SubText;
            lblAuthorSmall.Location = Olcek.P(new Point(25, 135));
            lblAuthorSmall.AutoSize = true;
            this.Controls.Add(lblAuthorSmall);

            txtAuthor = new TextBox();
            txtAuthor.Font = Yazi.Giris;
            txtAuthor.Location = Olcek.P(new Point(25, 153));
            txtAuthor.Size = Olcek.P(new Size(360, 28));
            txtAuthor.BorderStyle = BorderStyle.None;
            txtAuthor.BackColor = Theme.Canvas;
            txtAuthor.ForeColor = Theme.Text;
            this.Controls.Add(txtAuthor);

            Panel authorCizgi = new Panel();
            authorCizgi.Location = Olcek.P(new Point(25, 183));
            authorCizgi.Size = Olcek.P(new Size(360, 1));
            authorCizgi.BackColor = Theme.Border;
            this.Controls.Add(authorCizgi);

            // ── DURUM ────────────────────────────────
            Label lblStatusSmall = new Label();
            lblStatusSmall.Text = "STATUS";
            lblStatusSmall.Font = Yazi.Etiket;
            lblStatusSmall.ForeColor = Theme.SubText;
            lblStatusSmall.Location = Olcek.P(new Point(25, 200));
            lblStatusSmall.AutoSize = true;
            this.Controls.Add(lblStatusSmall);

            cmbStatus = new ComboBox();
            cmbStatus.Font = Yazi.Govde;
            cmbStatus.Location = Olcek.P(new Point(25, 218));
            cmbStatus.Size = Olcek.P(new Size(170, 28));
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.BackColor = Color.White;
            cmbStatus.Items.AddRange(LibraryStatus.Books);
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            // ── PUAN ─────────────────────────────────
            Label lblRatingSmall = new Label();
            lblRatingSmall.Text = "RATING";
            lblRatingSmall.Font = Yazi.Etiket;
            lblRatingSmall.ForeColor = Theme.SubText;
            lblRatingSmall.Location = Olcek.P(new Point(215, 200));
            lblRatingSmall.AutoSize = true;
            this.Controls.Add(lblRatingSmall);

            cmbRating = new ComboBox();
            cmbRating.Font = Yazi.Govde;
            cmbRating.Location = Olcek.P(new Point(215, 218));
            cmbRating.Size = Olcek.P(new Size(170, 28));
            cmbRating.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRating.BackColor = Color.White;
            cmbRating.Items.AddRange(new object[]
                { "☆ No Rating", "★ 1", "★★ 2", "★★★ 3", "★★★★ 4", "★★★★★ 5" });
            cmbRating.SelectedIndex = 0;
            this.Controls.Add(cmbRating);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = Olcek.P(new Point(0, 315));
            altPanel.Size = Olcek.P(new Size(420, 55));
            altPanel.BackColor = Theme.Surface;
            this.Controls.Add(altPanel);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = Yazi.Kucuk;
            btnCancel.Size = Olcek.P(new Size(90, 32));
            btnCancel.Location = Olcek.P(new Point(15, 11));
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Theme.ButonSessiz;
            btnCancel.ForeColor = Theme.ButonSessizYazi;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            RoundedButton btnSave = new RoundedButton();
            btnSave.Text = "Add Book";
            btnSave.Font = Yazi.GovdeKalin;
            btnSave.Size = Olcek.P(new Size(110, 36));
            btnSave.Location = Olcek.P(new Point(295, 9));
            btnSave.BackColor = Theme.ButonBirincil;
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            // Enter kaydeder, Esc kapatır: hiçbir pencerede klavye
            // karşılığı yoktu.
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;

            this.ResumeLayout();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a book title.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookItem kitap = new BookItem();
            kitap.Title = txtTitle.Text.Trim();
            kitap.Author = txtAuthor.Text.Trim();
            kitap.Status = cmbStatus.SelectedItem.ToString();
            kitap.Rating = cmbRating.SelectedIndex;
            kitap.Year = yil;

            if (!DatabaseUi.Try(this, "The book could not be saved.",
                    () => LibraryService.AddBook(kitap)))
                return;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

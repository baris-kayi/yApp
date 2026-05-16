using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using yApp.Services;

namespace yApp.Forms
{
    public partial class ProfileEditForm : Form
    {
        private Color clrBackground = Color.FromArgb(235, 240, 233);
        private Color clrHeader = Color.FromArgb(211, 120, 80);
        private Color clrAccent = Color.FromArgb(108, 120, 104);
        private Color clrText = Color.FromArgb(60, 50, 45);
        private Color clrSubText = Color.FromArgb(120, 120, 110);
        private Color clrBorder = Color.FromArgb(200, 195, 180);

        private TextBox txtFirstName;
        private TextBox txtLastName;

        public ProfileEditForm()
        {
            InitializeComponent();
            BuildUI();
            MevcutProfilYukle();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Text = "Edit Profile";
            this.Size = new Size(400, 320);
            this.MinimumSize = new Size(400, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = clrBackground;

            // ── HEADER ───────────────────────────────
            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 50;
            headerPanel.BackColor = clrHeader;
            this.Controls.Add(headerPanel);

            Label lblHeader = new Label();
            lblHeader.Text = "Edit Profile";
            lblHeader.Font = new Font("Trebuchet MS", 13, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(20, 12);
            headerPanel.Controls.Add(lblHeader);

            // ── İSİM ─────────────────────────────────
            Label lblFirstSmall = new Label();
            lblFirstSmall.Text = "FIRST NAME";
            lblFirstSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblFirstSmall.ForeColor = clrSubText;
            lblFirstSmall.Location = new Point(25, 70);
            lblFirstSmall.AutoSize = true;
            this.Controls.Add(lblFirstSmall);

            txtFirstName = new TextBox();
            txtFirstName.Font = new Font("Segoe UI", 11);
            txtFirstName.Location = new Point(25, 88);
            txtFirstName.Size = new Size(340, 28);
            txtFirstName.BorderStyle = BorderStyle.None;
            txtFirstName.BackColor = clrBackground;
            txtFirstName.ForeColor = clrText;
            this.Controls.Add(txtFirstName);

            Panel firstCizgi = new Panel();
            firstCizgi.Location = new Point(25, 118);
            firstCizgi.Size = new Size(340, 1);
            firstCizgi.BackColor = clrAccent;
            this.Controls.Add(firstCizgi);

            // ── SOYİSİM ──────────────────────────────
            Label lblLastSmall = new Label();
            lblLastSmall.Text = "LAST NAME";
            lblLastSmall.Font = new Font("Segoe UI", 7, FontStyle.Bold);
            lblLastSmall.ForeColor = clrSubText;
            lblLastSmall.Location = new Point(25, 135);
            lblLastSmall.AutoSize = true;
            this.Controls.Add(lblLastSmall);

            txtLastName = new TextBox();
            txtLastName.Font = new Font("Segoe UI", 11);
            txtLastName.Location = new Point(25, 153);
            txtLastName.Size = new Size(340, 28);
            txtLastName.BorderStyle = BorderStyle.None;
            txtLastName.BackColor = clrBackground;
            txtLastName.ForeColor = clrText;
            this.Controls.Add(txtLastName);

            Panel lastCizgi = new Panel();
            lastCizgi.Location = new Point(25, 183);
            lastCizgi.Size = new Size(340, 1);
            lastCizgi.BackColor = clrAccent;
            this.Controls.Add(lastCizgi);

            // ── ALT BUTONLAR ─────────────────────────
            Panel altPanel = new Panel();
            altPanel.Location = new Point(0, 230);
            altPanel.Size = new Size(400, 55);
            altPanel.BackColor = Color.FromArgb(220, 225, 218);
            this.Controls.Add(altPanel);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Font = new Font("Segoe UI", 9);
            btnCancel.Size = new Size(90, 32);
            btnCancel.Location = new Point(15, 11);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.BackColor = Color.FromArgb(220, 225, 218);
            btnCancel.ForeColor = clrSubText;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Click += (s, e) => this.Close();
            altPanel.Controls.Add(btnCancel);

            Button btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.Size = new Size(110, 36);
            btnSave.Location = new Point(275, 9);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.BackColor = clrHeader;
            btnSave.ForeColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                GraphicsPath path = new GraphicsPath();
                int r = 16;
                Rectangle rect = new Rectangle(0, 0,
                    btnSave.Width - 1, btnSave.Height - 1);
                path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                path.CloseAllFigures();
                btnSave.Region = new Region(path);
                using (SolidBrush brush = new SolidBrush(clrHeader))
                    e.Graphics.FillPath(brush, path);
                using (SolidBrush tb = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    e.Graphics.DrawString(btnSave.Text,
                        btnSave.Font, tb,
                        btnSave.ClientRectangle, sf);
                }
            };
            btnSave.Click += BtnSave_Click;
            altPanel.Controls.Add(btnSave);

            this.ResumeLayout();
        }

        private void MevcutProfilYukle()
        {
            string[] profil = LibraryService.GetProfile();
            txtFirstName.Text = profil[0];
            txtLastName.Text = profil[1];
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Please enter your first name.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibraryService.SaveProfile(
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim());

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}

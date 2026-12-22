
namespace LibraryManagment.UI.settings
{
    partial class AboutForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlSeparator;
        private System.Windows.Forms.Panel pnlDevelopers;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersionTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblReleaseTitle;
        private System.Windows.Forms.Label lblReleaseDate;
        private System.Windows.Forms.Label lblDescriptionTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblDevelopersTitle;
        private System.Windows.Forms.Label lblDeveloper1;
        private System.Windows.Forms.Label lblDeveloper2;
        private System.Windows.Forms.Label lblDeveloper3;
        private System.Windows.Forms.Label lblDeveloper4;
        private System.Windows.Forms.Label lblDeveloper5;
        private System.Windows.Forms.Label lblCopyright;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSeparator = new System.Windows.Forms.Panel();
            this.pnlDevelopers = new System.Windows.Forms.Panel();
            this.lblDevelopersTitle = new System.Windows.Forms.Label();
            this.lblDeveloper1 = new System.Windows.Forms.Label();
            this.lblDeveloper2 = new System.Windows.Forms.Label();
            this.lblDeveloper3 = new System.Windows.Forms.Label();
            this.lblDeveloper4 = new System.Windows.Forms.Label();
            this.lblDeveloper5 = new System.Windows.Forms.Label();
            this.lblVersionTitle = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblReleaseTitle = new System.Windows.Forms.Label();
            this.lblReleaseDate = new System.Windows.Forms.Label();
            this.lblDescriptionTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblCopyright = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlDevelopers.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.pictureBox1);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 69);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BorderRadius = 20;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 13.25F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(838, 7);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(149, 52);
            this.btnClose.TabIndex = 78;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LibraryManagment.UI.Properties.Resources.Project_Icon;
            this.pictureBox1.Location = new System.Drawing.Point(11, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(110, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(126, 21);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(455, 41);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "About Library Management System";
            // 
            // pnlSeparator
            // 
            this.pnlSeparator.BackColor = System.Drawing.Color.LightSkyBlue;
            this.pnlSeparator.Location = new System.Drawing.Point(54, 288);
            this.pnlSeparator.Margin = new System.Windows.Forms.Padding(2);
            this.pnlSeparator.Name = "pnlSeparator";
            this.pnlSeparator.Size = new System.Drawing.Size(888, 10);
            this.pnlSeparator.TabIndex = 7;
            // 
            // pnlDevelopers
            // 
            this.pnlDevelopers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlDevelopers.Controls.Add(this.lblDevelopersTitle);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper1);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper2);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper3);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper4);
            this.pnlDevelopers.Controls.Add(this.lblDeveloper5);
            this.pnlDevelopers.Location = new System.Drawing.Point(53, 343);
            this.pnlDevelopers.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDevelopers.Name = "pnlDevelopers";
            this.pnlDevelopers.Size = new System.Drawing.Size(889, 175);
            this.pnlDevelopers.TabIndex = 8;
            // 
            // lblDevelopersTitle
            // 
            this.lblDevelopersTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDevelopersTitle.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblDevelopersTitle.Location = new System.Drawing.Point(15, 10);
            this.lblDevelopersTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDevelopersTitle.Name = "lblDevelopersTitle";
            this.lblDevelopersTitle.Size = new System.Drawing.Size(300, 28);
            this.lblDevelopersTitle.TabIndex = 0;
            this.lblDevelopersTitle.Text = "Developed By";
            // 
            // lblDeveloper1
            // 
            this.lblDeveloper1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper1.ForeColor = System.Drawing.Color.White;
            this.lblDeveloper1.Location = new System.Drawing.Point(26, 49);
            this.lblDeveloper1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeveloper1.Name = "lblDeveloper1";
            this.lblDeveloper1.Size = new System.Drawing.Size(240, 20);
            this.lblDeveloper1.TabIndex = 1;
            this.lblDeveloper1.Text = "01-  Omar Sami";
            // 
            // lblDeveloper2
            // 
            this.lblDeveloper2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper2.ForeColor = System.Drawing.Color.White;
            this.lblDeveloper2.Location = new System.Drawing.Point(26, 80);
            this.lblDeveloper2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeveloper2.Name = "lblDeveloper2";
            this.lblDeveloper2.Size = new System.Drawing.Size(240, 20);
            this.lblDeveloper2.TabIndex = 2;
            this.lblDeveloper2.Text = "02-  Miyad Ayad";
            // 
            // lblDeveloper3
            // 
            this.lblDeveloper3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper3.ForeColor = System.Drawing.Color.White;
            this.lblDeveloper3.Location = new System.Drawing.Point(300, 49);
            this.lblDeveloper3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeveloper3.Name = "lblDeveloper3";
            this.lblDeveloper3.Size = new System.Drawing.Size(240, 20);
            this.lblDeveloper3.TabIndex = 3;
            this.lblDeveloper3.Text = "03- Ammar Samir";
            // 
            // lblDeveloper4
            // 
            this.lblDeveloper4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper4.ForeColor = System.Drawing.Color.White;
            this.lblDeveloper4.Location = new System.Drawing.Point(300, 80);
            this.lblDeveloper4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeveloper4.Name = "lblDeveloper4";
            this.lblDeveloper4.Size = new System.Drawing.Size(226, 20);
            this.lblDeveloper4.TabIndex = 4;
            this.lblDeveloper4.Text = "04-  Anas Mufeed";
            // 
            // lblDeveloper5
            // 
            this.lblDeveloper5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDeveloper5.ForeColor = System.Drawing.Color.White;
            this.lblDeveloper5.Location = new System.Drawing.Point(26, 110);
            this.lblDeveloper5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeveloper5.Name = "lblDeveloper5";
            this.lblDeveloper5.Size = new System.Drawing.Size(240, 20);
            this.lblDeveloper5.TabIndex = 5;
            this.lblDeveloper5.Text = "05-  Mostafa Jamal";
            // 
            // lblVersionTitle
            // 
            this.lblVersionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVersionTitle.Location = new System.Drawing.Point(78, 133);
            this.lblVersionTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVersionTitle.Name = "lblVersionTitle";
            this.lblVersionTitle.Size = new System.Drawing.Size(105, 24);
            this.lblVersionTitle.TabIndex = 1;
            this.lblVersionTitle.Text = "Version:";
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblVersion.Location = new System.Drawing.Point(187, 133);
            this.lblVersion.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(188, 24);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "1.0.0";
            // 
            // lblReleaseTitle
            // 
            this.lblReleaseTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblReleaseTitle.Location = new System.Drawing.Point(78, 166);
            this.lblReleaseTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReleaseTitle.Name = "lblReleaseTitle";
            this.lblReleaseTitle.Size = new System.Drawing.Size(105, 24);
            this.lblReleaseTitle.TabIndex = 3;
            this.lblReleaseTitle.Text = "Release Date:";
            // 
            // lblReleaseDate
            // 
            this.lblReleaseDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblReleaseDate.Location = new System.Drawing.Point(187, 166);
            this.lblReleaseDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblReleaseDate.Name = "lblReleaseDate";
            this.lblReleaseDate.Size = new System.Drawing.Size(225, 24);
            this.lblReleaseDate.TabIndex = 4;
            this.lblReleaseDate.Text = "December 2026";
            // 
            // lblDescriptionTitle
            // 
            this.lblDescriptionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDescriptionTitle.Location = new System.Drawing.Point(78, 198);
            this.lblDescriptionTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescriptionTitle.Name = "lblDescriptionTitle";
            this.lblDescriptionTitle.Size = new System.Drawing.Size(105, 24);
            this.lblDescriptionTitle.TabIndex = 5;
            this.lblDescriptionTitle.Text = "Description:";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblDescription.Location = new System.Drawing.Point(187, 198);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(428, 53);
            this.lblDescription.TabIndex = 6;
            this.lblDescription.Text = "Library Management System is designed to manage books,\r\nmembers and borrowing ope" +
    "rations easily and efficiently.";
            // 
            // lblCopyright
            // 
            this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblCopyright.ForeColor = System.Drawing.Color.Gray;
            this.lblCopyright.Location = new System.Drawing.Point(27, 567);
            this.lblCopyright.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCopyright.Name = "lblCopyright";
            this.lblCopyright.Size = new System.Drawing.Size(412, 24);
            this.lblCopyright.TabIndex = 9;
            this.lblCopyright.Text = "© 2026 Library Management System. All Rights Reserved.";
            // 
            // pnlContent
            // 
            this.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlContent.Controls.Add(this.lblDescriptionTitle);
            this.pnlContent.Controls.Add(this.lblVersionTitle);
            this.pnlContent.Controls.Add(this.lblDescription);
            this.pnlContent.Controls.Add(this.lblVersion);
            this.pnlContent.Controls.Add(this.lblReleaseDate);
            this.pnlContent.Controls.Add(this.lblReleaseTitle);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1000, 600);
            this.pnlContent.TabIndex = 10;
            // 
            // AboutForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSeparator);
            this.Controls.Add(this.pnlDevelopers);
            this.Controls.Add(this.lblCopyright);
            this.Controls.Add(this.pnlContent);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About Library Management System";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlDevelopers.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnClose;
    }
}

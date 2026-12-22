namespace LibraryManagment.UI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.loanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.BooksTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.AddBookTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.ListBooksTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.BookCopiesTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.AddCopiesTSMI = new System.Windows.Forms.ToolStripMenuItem();
            this.listTMSI = new System.Windows.Forms.ToolStripMenuItem();
            this.listAllBooksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.finesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.listToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.listToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.UserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.databaseBackupToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ExittoolStripMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.menuStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStripMain
            // 
            this.menuStripMain.BackColor = System.Drawing.Color.White;
            this.menuStripMain.Font = new System.Drawing.Font("Segoe UI", 23F);
            this.menuStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loanToolStripMenuItem,
            this.bookToolStripMenuItem,
            this.customersToolStripMenuItem,
            this.finesToolStripMenuItem,
            this.usersToolStripMenuItem,
            this.settingsToolStripMenuItem,
            this.ExittoolStripMenu,
            this.logoutToolStripMenuItem});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.menuStripMain.Size = new System.Drawing.Size(1386, 72);
            this.menuStripMain.TabIndex = 0;
            this.menuStripMain.Text = "menuStrip1";
            // 
            // loanToolStripMenuItem
            // 
            this.loanToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.loanToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem,
            this.listToolStripMenuItem});
            this.loanToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.loanToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_loan;
            this.loanToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.loanToolStripMenuItem.Name = "loanToolStripMenuItem";
            this.loanToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.loanToolStripMenuItem.Size = new System.Drawing.Size(158, 62);
            this.loanToolStripMenuItem.Text = "Loans";
            // 
            // addToolStripMenuItem
            // 
            this.addToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.addToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.addToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.addToolStripMenuItem.Name = "addToolStripMenuItem";
            this.addToolStripMenuItem.Size = new System.Drawing.Size(236, 46);
            this.addToolStripMenuItem.Text = "New Loan";
            this.addToolStripMenuItem.Click += new System.EventHandler(this.addToolStripMenuItem_Click);
            // 
            // listToolStripMenuItem
            // 
            this.listToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.listToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.listToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.transaction_history;
            this.listToolStripMenuItem.Name = "listToolStripMenuItem";
            this.listToolStripMenuItem.Size = new System.Drawing.Size(236, 46);
            this.listToolStripMenuItem.Text = "All Loans";
            this.listToolStripMenuItem.Click += new System.EventHandler(this.listToolStripMenuItem_Click);
            // 
            // bookToolStripMenuItem
            // 
            this.bookToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.bookToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BooksTSMI,
            this.BookCopiesTSMI,
            this.listAllBooksToolStripMenuItem});
            this.bookToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.bookToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_Books;
            this.bookToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.bookToolStripMenuItem.Name = "bookToolStripMenuItem";
            this.bookToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.bookToolStripMenuItem.Size = new System.Drawing.Size(160, 62);
            this.bookToolStripMenuItem.Text = "Books";
            // 
            // BooksTSMI
            // 
            this.BooksTSMI.BackColor = System.Drawing.Color.White;
            this.BooksTSMI.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddBookTSMI,
            this.ListBooksTSMI});
            this.BooksTSMI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BooksTSMI.Image = global::LibraryManagment.UI.Properties.Resources.icon_Books;
            this.BooksTSMI.Name = "BooksTSMI";
            this.BooksTSMI.Size = new System.Drawing.Size(281, 46);
            this.BooksTSMI.Text = "Books";
            // 
            // AddBookTSMI
            // 
            this.AddBookTSMI.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.AddBookTSMI.Name = "AddBookTSMI";
            this.AddBookTSMI.Size = new System.Drawing.Size(233, 46);
            this.AddBookTSMI.Text = "Add Book";
            this.AddBookTSMI.Click += new System.EventHandler(this.AddBookTSMI_Click);
            // 
            // ListBooksTSMI
            // 
            this.ListBooksTSMI.Image = global::LibraryManagment.UI.Properties.Resources.icon_Books;
            this.ListBooksTSMI.Name = "ListBooksTSMI";
            this.ListBooksTSMI.Size = new System.Drawing.Size(233, 46);
            this.ListBooksTSMI.Text = "All Books";
            this.ListBooksTSMI.Click += new System.EventHandler(this.ListBooksTSMI_Click);
            // 
            // BookCopiesTSMI
            // 
            this.BookCopiesTSMI.BackColor = System.Drawing.Color.White;
            this.BookCopiesTSMI.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AddCopiesTSMI,
            this.listTMSI});
            this.BookCopiesTSMI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.BookCopiesTSMI.Image = global::LibraryManagment.UI.Properties.Resources.icon_book2;
            this.BookCopiesTSMI.Name = "BookCopiesTSMI";
            this.BookCopiesTSMI.Size = new System.Drawing.Size(281, 46);
            this.BookCopiesTSMI.Text = "Book Copies";
            // 
            // AddCopiesTSMI
            // 
            this.AddCopiesTSMI.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.AddCopiesTSMI.Name = "AddCopiesTSMI";
            this.AddCopiesTSMI.Size = new System.Drawing.Size(313, 46);
            this.AddCopiesTSMI.Text = "Add Book Copy";
            this.AddCopiesTSMI.Click += new System.EventHandler(this.AddCopiesTSMI_Click);
            // 
            // listTMSI
            // 
            this.listTMSI.Image = global::LibraryManagment.UI.Properties.Resources.icon_book2;
            this.listTMSI.Name = "listTMSI";
            this.listTMSI.Size = new System.Drawing.Size(313, 46);
            this.listTMSI.Text = "All Book Copies";
            this.listTMSI.Click += new System.EventHandler(this.ListCopiesTSMI_Click);
            // 
            // listAllBooksToolStripMenuItem
            // 
            this.listAllBooksToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.transaction_history;
            this.listAllBooksToolStripMenuItem.Name = "listAllBooksToolStripMenuItem";
            this.listAllBooksToolStripMenuItem.Size = new System.Drawing.Size(281, 46);
            this.listAllBooksToolStripMenuItem.Text = "List All Books";
            this.listAllBooksToolStripMenuItem.Click += new System.EventHandler(this.listAllBooksToolStripMenuItem_Click);
            // 
            // customersToolStripMenuItem
            // 
            this.customersToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.customersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listToolStripMenuItem4,
            this.addToolStripMenuItem1});
            this.customersToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.customersToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_Customer;
            this.customersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.customersToolStripMenuItem.Name = "customersToolStripMenuItem";
            this.customersToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.customersToolStripMenuItem.Size = new System.Drawing.Size(224, 62);
            this.customersToolStripMenuItem.Text = "Customers";
            // 
            // listToolStripMenuItem4
            // 
            this.listToolStripMenuItem4.BackColor = System.Drawing.Color.White;
            this.listToolStripMenuItem4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.listToolStripMenuItem4.Image = global::LibraryManagment.UI.Properties.Resources.icon_Customer;
            this.listToolStripMenuItem4.Name = "listToolStripMenuItem4";
            this.listToolStripMenuItem4.Size = new System.Drawing.Size(297, 46);
            this.listToolStripMenuItem4.Text = "All Customers";
            this.listToolStripMenuItem4.Click += new System.EventHandler(this.listToolStripMenuItem4_Click);
            // 
            // addToolStripMenuItem1
            // 
            this.addToolStripMenuItem1.BackColor = System.Drawing.Color.White;
            this.addToolStripMenuItem1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.addToolStripMenuItem1.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.addToolStripMenuItem1.Name = "addToolStripMenuItem1";
            this.addToolStripMenuItem1.Size = new System.Drawing.Size(297, 46);
            this.addToolStripMenuItem1.Text = "Add Customer";
            this.addToolStripMenuItem1.Click += new System.EventHandler(this.addToolStripMenuItem1_Click);
            // 
            // finesToolStripMenuItem
            // 
            this.finesToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.finesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem3,
            this.listToolStripMenuItem5});
            this.finesToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.finesToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_fine;
            this.finesToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.finesToolStripMenuItem.Name = "finesToolStripMenuItem";
            this.finesToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.finesToolStripMenuItem.Size = new System.Drawing.Size(148, 62);
            this.finesToolStripMenuItem.Text = "Fines";
            // 
            // addToolStripMenuItem3
            // 
            this.addToolStripMenuItem3.BackColor = System.Drawing.Color.White;
            this.addToolStripMenuItem3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.addToolStripMenuItem3.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.addToolStripMenuItem3.Name = "addToolStripMenuItem3";
            this.addToolStripMenuItem3.Size = new System.Drawing.Size(221, 46);
            this.addToolStripMenuItem3.Text = "Add Fine";
            this.addToolStripMenuItem3.Click += new System.EventHandler(this.addToolStripMenuItem3_Click);
            // 
            // listToolStripMenuItem5
            // 
            this.listToolStripMenuItem5.BackColor = System.Drawing.Color.White;
            this.listToolStripMenuItem5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.listToolStripMenuItem5.Image = global::LibraryManagment.UI.Properties.Resources.icon_fine;
            this.listToolStripMenuItem5.Name = "listToolStripMenuItem5";
            this.listToolStripMenuItem5.Size = new System.Drawing.Size(221, 46);
            this.listToolStripMenuItem5.Text = "All Fines";
            this.listToolStripMenuItem5.Click += new System.EventHandler(this.listToolStripMenuItem5_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.usersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addToolStripMenuItem4,
            this.listToolStripMenuItem6});
            this.usersToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.usersToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_user;
            this.usersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(152, 62);
            this.usersToolStripMenuItem.Text = "Users";
            // 
            // addToolStripMenuItem4
            // 
            this.addToolStripMenuItem4.BackColor = System.Drawing.Color.White;
            this.addToolStripMenuItem4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.addToolStripMenuItem4.Image = global::LibraryManagment.UI.Properties.Resources.icon_user;
            this.addToolStripMenuItem4.Name = "addToolStripMenuItem4";
            this.addToolStripMenuItem4.Size = new System.Drawing.Size(225, 46);
            this.addToolStripMenuItem4.Text = "All Users";
            this.addToolStripMenuItem4.Click += new System.EventHandler(this.addToolStripMenuItem4_Click);
            // 
            // listToolStripMenuItem6
            // 
            this.listToolStripMenuItem6.BackColor = System.Drawing.Color.White;
            this.listToolStripMenuItem6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.listToolStripMenuItem6.Image = global::LibraryManagment.UI.Properties.Resources.icon_add;
            this.listToolStripMenuItem6.Name = "listToolStripMenuItem6";
            this.listToolStripMenuItem6.Size = new System.Drawing.Size(225, 46);
            this.listToolStripMenuItem6.Text = "Add User";
            this.listToolStripMenuItem6.Click += new System.EventHandler(this.listToolStripMenuItem6_Click);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.UserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem,
            this.applicationToolStripMenuItem,
            this.aboutToolStripMenuItem1});
            this.settingsToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.settingsToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_Settings;
            this.settingsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(189, 62);
            this.settingsToolStripMenuItem.Text = "Settings";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.settingsToolStripMenuItem_Click);
            // 
            // UserInfoToolStripMenuItem
            // 
            this.UserInfoToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.UserInfoToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.UserInfoToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_info;
            this.UserInfoToolStripMenuItem.Name = "UserInfoToolStripMenuItem";
            this.UserInfoToolStripMenuItem.Size = new System.Drawing.Size(340, 46);
            this.UserInfoToolStripMenuItem.Text = "Current User Info";
            this.UserInfoToolStripMenuItem.Click += new System.EventHandler(this.UserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.changePasswordToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.changePasswordToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_password;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(340, 46);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            this.changePasswordToolStripMenuItem.Click += new System.EventHandler(this.changePasswordToolStripMenuItem_Click);
            // 
            // applicationToolStripMenuItem
            // 
            this.applicationToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.applicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.databaseBackupToolStripMenuItem});
            this.applicationToolStripMenuItem.Enabled = false;
            this.applicationToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.applicationToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_Settings;
            this.applicationToolStripMenuItem.Name = "applicationToolStripMenuItem";
            this.applicationToolStripMenuItem.Size = new System.Drawing.Size(340, 46);
            this.applicationToolStripMenuItem.Text = "Application";
            // 
            // databaseBackupToolStripMenuItem
            // 
            this.databaseBackupToolStripMenuItem.Name = "databaseBackupToolStripMenuItem";
            this.databaseBackupToolStripMenuItem.Size = new System.Drawing.Size(331, 46);
            this.databaseBackupToolStripMenuItem.Text = "Database Backup";
            this.databaseBackupToolStripMenuItem.Click += new System.EventHandler(this.databaseBackupToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem1
            // 
            this.aboutToolStripMenuItem1.BackColor = System.Drawing.Color.White;
            this.aboutToolStripMenuItem1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.aboutToolStripMenuItem1.Image = global::LibraryManagment.UI.Properties.Resources.Project_Icon;
            this.aboutToolStripMenuItem1.Name = "aboutToolStripMenuItem1";
            this.aboutToolStripMenuItem1.Size = new System.Drawing.Size(340, 46);
            this.aboutToolStripMenuItem1.Text = "About";
            this.aboutToolStripMenuItem1.Click += new System.EventHandler(this.aboutToolStripMenuItem1_Click);
            // 
            // ExittoolStripMenu
            // 
            this.ExittoolStripMenu.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ExittoolStripMenu.BackColor = System.Drawing.Color.White;
            this.ExittoolStripMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.ExittoolStripMenu.Image = global::LibraryManagment.UI.Properties.Resources.icon_Exit;
            this.ExittoolStripMenu.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.ExittoolStripMenu.MergeAction = System.Windows.Forms.MergeAction.Insert;
            this.ExittoolStripMenu.Name = "ExittoolStripMenu";
            this.ExittoolStripMenu.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.ExittoolStripMenu.Size = new System.Drawing.Size(127, 62);
            this.ExittoolStripMenu.Text = "Exit";
            this.ExittoolStripMenu.Click += new System.EventHandler(this.ExittoolStripMenu_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.BackColor = System.Drawing.Color.White;
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.logoutToolStripMenuItem.Image = global::LibraryManagment.UI.Properties.Resources.icon_logout;
            this.logoutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(184, 62);
            this.logoutToolStripMenuItem.Text = "Log out";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(660, 667);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(627, 65);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Library Managment System";
            // 
            // pbLogo
            // 
            this.pbLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.Image = global::LibraryManagment.UI.Properties.Resources.Project_Icon;
            this.pbLogo.Location = new System.Drawing.Point(521, 252);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(395, 280);
            this.pbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogo.TabIndex = 1;
            this.pbLogo.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.BackgroundImage = global::LibraryManagment.UI.Properties.Resources.wp3272413_wallpaper_hd_dark_blue;
            this.ClientSize = new System.Drawing.Size(1386, 756);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pbLogo);
            this.Controls.Add(this.menuStripMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main Menu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem loanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bookToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ListBookCopiesTSMI;
        private System.Windows.Forms.ToolStripMenuItem customersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem finesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem5;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem listToolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem UserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem applicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.ToolStripMenuItem BooksTSMI;
        private System.Windows.Forms.ToolStripMenuItem BookCopiesTSMI;
        private System.Windows.Forms.ToolStripMenuItem AddBookTSMI;
        private System.Windows.Forms.ToolStripMenuItem ListBooksTSMI;
        private System.Windows.Forms.ToolStripMenuItem AddCopiesTSMI;
        private System.Windows.Forms.ToolStripMenuItem addToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem databaseBackupToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem listTMSI;
        private System.Windows.Forms.ToolStripMenuItem ExittoolStripMenu;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ToolStripMenuItem listAllBooksToolStripMenuItem;
    }
}


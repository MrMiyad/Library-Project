using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace LibraryManagment.UI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlContent.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Please enter your User Name");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, null);
            }
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPassword, "Please enter your password");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPassword, null);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                errorProvider1.SetError(btnLogin, "Please fill in all required fields.");
            else
                errorProvider1.SetError(btnLogin, null);

            string UserName = txtUserName.Text.Trim();

            string PasswordHash = clsGlobal.ComputeHash(txtPassword.Text.Trim());

            //string PasswordHash = txtPassword.Text.Trim();

            UserDTO User = UserService.GetUserByUsernameAndPassword(UserName, PasswordHash);


            if (User != null)
            {
                if (User.IsActive != true)
                {
                    txtUserName.Focus();
                    MessageBox.Show("This user in not Active", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    clsLogEvent.Log($"Inactive user {UserName} attempted to log in.", EventLogEntryType.Warning);
                    return;
                }
                if (chkRememberMe.Checked == true)
                {
                    clsGlobal.WriteInRegister("UserName", UserName);

                }
                else
                {
                    clsGlobal.DeleteInRegister("UserName");
                }
                clsLogEvent.Log($"User {UserName} logged in successfully.", EventLogEntryType.Information);
                clsGlobal.CurrentUser = User;

                MainForm frm = new MainForm();

                this.Hide();
                frm.ShowDialog();
                this.Close();
                Application.Exit();
            }
            else
            {
                txtUserName.Focus();
                MessageBox.Show("this user is not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                clsLogEvent.Log($"Failed login attempt for username: {UserName}", EventLogEntryType.Warning);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

            string username = clsGlobal.ReadInRegister("UserName") ?? "";

            if (!string.IsNullOrEmpty(username))
            {
                chkRememberMe.Checked = true;
                txtUserName.Text = username;
            }
            else
            {
                chkRememberMe.Checked = false;
            }
        }

        private void LoginForm_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }
    }
}

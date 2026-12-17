using LibraryManagment.BLL;
using LibraryManagment.DTO;
using LibraryManagment.UI.Global;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Users.Forms
{
    public partial class AddUpdateUserForm : Form
    {
        int? userID = null;
        UserDTO User;

        enum enMode
        { AddNew = 1,Update =2 }
        enMode _Mode;
        public AddUpdateUserForm()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public AddUpdateUserForm(int ? userID)
        {
            InitializeComponent();
            this.userID = userID;
            _Mode = enMode.Update;
        
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (txtName.Text == "")
            {
                btnNext.Enabled = false;
                return;
            }
            else
            {
                btnNext.Enabled = true;
                tabControl.SelectedTab = tabPage2;

            }
            
        }

        void _LoadInfo()
        {
            User = UserService.GetUserByID(userID);
            if (User != null)
            {
                lTitle.Text = "Update User";

                txtName.Text = User.FullName;
                cbRole.Text = User.Role;
                txtUserName.Text = User.Username;
                chkIsActive.Checked = User.IsActive;
                txtUserName.Enabled = false;
            }
        }

        private void AddUpdateUserForm_Load(object sender, EventArgs e)
        {
            var headerMovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;

            cbRole.SelectedIndex = 0;
            if(_Mode == enMode.AddNew)
            {
                btnNext.Enabled = false;
                tabPage2.Enabled = false;
                User = new UserDTO();
                lTitle.Text = "Add New User";
                return;
            }
            _LoadInfo();
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPage1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
                return;

            User.FullName = txtName.Text.Trim();
            User.Role = cbRole.Text;
            User.Username = txtUserName.Text.Trim();
            User.PasswordHash = txtPassword.Text.Trim();
            
            //confert password to HashPassword
            User.PasswordHash = clsGlobal.ComputeHash(txtPassword.Text.Trim());
            
            User.IsActive = chkIsActive.Checked;

            if (_Mode == enMode.AddNew)
            {
                userID = UserService.Create(User);
                if (userID.HasValue)
                {
                    MessageBox.Show("User created successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lUserID.Text = userID.ToString();
                    btnSave.Enabled = false;
                    txtUserName.Enabled = false;
                    lTitle.Text = "Update User";
                    return;
                }
                else
                    MessageBox.Show("Failed to create User.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (UserService.Update(User))
                {
                    MessageBox.Show("User Updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                }
                else
                    MessageBox.Show("Failed to Update User.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {

            TextBox Temp = ((TextBox)sender);

            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }

        }



        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            ValidateEmptyTextBox(sender, e);


            if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                errorProvider1.SetError(txtConfirmPassword, "not match");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, null);
            }

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if(txtName.Text != "")
            {
                btnNext.Enabled = true;
                tabPage2.Enabled = true;
            }
        }
    }
}

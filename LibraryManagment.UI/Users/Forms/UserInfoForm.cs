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
    public partial class UserInfoForm : Form
    {
        int? userID = null;
        public UserInfoForm(int ? userID)
        {
            InitializeComponent();
            this.userID = userID;
            var headerMovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            userInfoControl1.LoadUserInfo(userID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

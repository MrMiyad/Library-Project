using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Misc
{
    public partial class SendEmailForm : Form
    {
        private string _Email;

        public SendEmailForm(string Email)
        {
            _Email = Email;
            InitializeComponent();
            var headerMovementHelper = new Global.HeaderMovmentHelper(this);
            this.pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren()) return;


            //EmailService Code

        }

        private void SendEmailForm_Load(object sender, EventArgs e)
        {
            txtRecipient.Text = _Email;
        }

        private void txtRecipient_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtRecipient.Text))
            {
                errorProvider.SetError(txtRecipient, "Enter Recipient");
                e.Cancel = true;
            }
            else if(!txtRecipient.Text.Contains("@")&&!txtRecipient.Text.Contains(".com"))
            {
                errorProvider.SetError(txtRecipient, "Invalid Email");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtRecipient,null);
                e.Cancel = false;
            }
        }

        private void txtSubject_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtSubject.Text))
            {
                errorProvider.SetError(txtSubject, "Enter Subject");
                e.Cancel= true;
            }
            else
            {
                errorProvider.SetError(txtSubject, null);
                e.Cancel=false;

            }
        }

        private void txtBody_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtBody.Text))
            {
                errorProvider.SetError(txtBody, "Enter Body");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(txtBody, null);
                e.Cancel = false;

            }
        }
    }
}

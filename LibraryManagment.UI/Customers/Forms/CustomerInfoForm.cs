using LibraryManagment.DTO;
using LibraryManagment.UI.Customers.Controls;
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

namespace LibraryManagment.UI.Customers.Forms
{
    public partial class CustomerInfoForm : Form
    {
        int? customerID = null;
        public CustomerInfoForm(int? customerID)
        {
            InitializeComponent();
            this.customerID = customerID;
            var headerMovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += headerMovementHelper.pnlContent_MouseDown;
        }

        private void CustomerInfoForm_Load(object sender, EventArgs e)
        {
            if (customerID != null)
            {
                customerInfoControl1.LoadInfo(customerID);
               usLoanHistory1.LoadLoanHistory(customerID);

            }       
       }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using LibraryManagment.UI.Global;
using LibraryManagment.UI.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Loans.Forms
{
    public partial class SelectCustomerForm : Form
    {
        public SelectCustomerForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        DataTable dtCustomers;

        public int? SelectedCustomerID { get; set; }

        public string SelectedCustomerInfo { get; set; } 

        private void SelectCustomerForm_Load(object sender, EventArgs e)
        {
            dtCustomers = BLL.CustomerService.GetAllCustomers();
            dgvCustomers.DataSource= dtCustomers;
            cmbSearch.SelectedIndex = 0;

            if (dgvCustomers.Rows.Count == 0)
            {
                btnSelect.Enabled = false;
                return;
            }
            clsStyle.StyleDataGridView(dgvCustomers);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Form frm = new UI.Customers.Forms.AddUpdateCustomerForm();
            frm.ShowDialog();
            SelectCustomerForm_Load(null, null);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedCustomerID=(int)dgvCustomers.SelectedRows[0].Cells[0].Value;
            SelectedCustomerInfo = $"{dgvCustomers.SelectedRows[0].Cells["FullName"].Value.ToString()} [ ID : {SelectedCustomerID} ] ";
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string column = cmbSearch.Text;
            string value = txtSearch.Text.Trim();

            if (column.Contains("ID"))
            {
                if (int.TryParse(value, out int id))
                    dtCustomers.DefaultView.RowFilter = $"{column} = {id}";
                else
                    dtCustomers.DefaultView.RowFilter = "";

            }
            else
            {
                dtCustomers.DefaultView.RowFilter = $"[{column}] LIKE '%{value}%'";
            }

        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cmbSearch.SelectedIndex==0)
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }
    }
}

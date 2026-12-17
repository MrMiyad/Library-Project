using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LibraryManagment.DTO;
using LibraryManagment.UI.Fines.Forms;
using LibraryManagment.UI.Global;
using LibraryManagment.UI.Global_Classes;

namespace LibraryManagment.UI.Loans.Forms
{


    public partial class ListLoansForm : Form
    {


        public ListLoansForm()
        {
            InitializeComponent();
            HeaderMovmentHelper MovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown+= MovementHelper.pnlContent_MouseDown;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ListLoansForm_Load(object sender, EventArgs e)
        {
            
            dgvLoans.DataSource = BLL.LoanService.GetAllLoans_View();

            
            if (dgvLoans.Rows.Count <= 0)
            {
                dgvLoans.Visible = false;
                lblNoLoans.Visible = true;
                lblTotalRecords.Visible= false;
                lblCount.Visible= false;
                return;
            }

            dgvLoans.Columns["LoanID"].HeaderText = "ID";
            dgvLoans.DefaultCellStyle.NullValue = "Not Returned";
            dgvLoans.Columns["CreatedByUser"].HeaderText = "By User";

            clsStyle.StyleDataGridView(dgvLoans);
            dgvLoans.Rows[0].Selected = true;



            lblCount.Text = dgvLoans.RowCount.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Form frm = new LoanEditorForm())
            {
                frm.ShowDialog();
                    ListLoansForm_Load(this, null);
            }

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form frm = new LoanEditorForm((int)dgvLoans.SelectedRows[0].Cells[0].Value))
            {
                frm.ShowDialog();
                ListLoansForm_Load(this, null);
            }
        }

        private void informationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form frm = new LoanInformationForm((int)dgvLoans.SelectedRows[0].Cells[0].Value))
                frm.ShowDialog();
            
        }

        private void addFineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FineEditorForm frm = new FineEditorForm((int)dgvLoans.SelectedRows[0].Cells[0].Value,true))
                frm.ShowDialog();
        }

        private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
        {
            bool IsReturned = dgvLoans.SelectedRows[0].Cells["ReturnDate"].Value.ToString() == "";
            toolStripSetAsReturned.Enabled = IsReturned;
            editToolStripMenuItem.Enabled = IsReturned;
        }

        private void toolStripSetAsReturned_Click(object sender, EventArgs e)
        {
            using(Form frm=new ReturnLoanForm((int)dgvLoans.SelectedRows[0].Cells[0].Value))
            {
                frm.ShowDialog();
                ListLoansForm_Load(this,null);
            }
        }

        private void emailToCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int CustomerID = (int)dgvLoans.SelectedRows[0].Cells["CustomerID"].Value;
            CustomerDTO customer = BLL.CustomerService.GetCustomerByID(CustomerID);

            if (customer == null) return;

            using (Form frm=new Misc.SendEmailForm(customer.Email))
            {
                frm.ShowDialog();
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

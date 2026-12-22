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
    public partial class SelectBookCopyForm : Form
    {

        DataTable dtbooks;

        public int? SelectedBookCopyID { get; set; }

        public string SelectedBookInfo { get; set; }

        public SelectBookCopyForm()
        {
            InitializeComponent();
            HeaderMovmentHelper movmentHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += movmentHelper.pnlContent_MouseDown;
        }

        private void SelectBookCopyForm_Load(object sender, EventArgs e)
        {      
            dtbooks =  BLL.BookCopyService.GetAllAvailableCopies();
            dgvCopies.DataSource = dtbooks;


            if (dgvCopies.RowCount == 0) return;

            clsStyle.StyleDataGridView(dgvCopies);
            dgvCopies.DefaultCellStyle.NullValue = "N/A";

            if (string.IsNullOrEmpty(txtSearch.Text))
                cmbSearch.SelectedIndex = 0;
            else
                txtSearch_TextChanged(null, null);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            SelectedBookCopyID = (int)dgvCopies.SelectedRows[0].Cells[0].Value;
            SelectedBookInfo = $"{dgvCopies.SelectedRows[0].Cells["Title"].Value} [ ID : {SelectedBookCopyID} ]";
            this.Close();
        }

        private void cmbSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cmbSearch.SelectedIndex<2)
                e.Handled = (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar));
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dtbooks == null) return;

           string column=cmbSearch.Text;
           string value=txtSearch.Text.Trim();
            
            if(column.Contains("ID"))
            {
                if (int.TryParse(value, out int id))
                    dtbooks.DefaultView.RowFilter = $"{column} = {id}";
                else
                    dtbooks.DefaultView.RowFilter = "";

            }
            else
            {
                dtbooks.DefaultView.RowFilter = $"[{column}] LIKE '%{value}%'";
            }

        }

        public void SetSerach(string Search,int index)
        {
            cmbSearch.SelectedIndex = index;
            txtSearch.Text=Search;
        }

    }
}

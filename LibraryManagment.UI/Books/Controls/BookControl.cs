using LibraryManagment.DTO;
using LibraryManagment.DTO.Enums;
using LibraryManagment.UI.Books.Forms;
using LibraryManagment.UI.Loans.Forms;
using LibraryManagment.UI.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Books.Controls
{
    public partial class BookControl : UserControl
    {

        public BookCardDTO BookData { get; set; }

        public BookControl(BookCardDTO bookData)
        {
            InitializeComponent();
            BookData = bookData;
        }

        private void BookControl_Load(object sender, EventArgs e)
        {
            if (BookData == null)
            {
                pbImage.Image = Resources.icon_defaultBook;
                btnInfo.Enabled = false;
                btnAddLoan.Enabled = false;
                lblCategory.Visible = false;
                return;
            }

            if (!string.IsNullOrEmpty(BookData.ImagePath))
            {
                pbImage.ImageLocation = BookData.ImagePath;
            }
            else
            {
                pbImage.Image = Resources.icon_defaultBook;
            }

            lblCategory.Text = EnumHelper.GetBookCategory(BookData.Category);
            btnAddLoan.Enabled = true;
            btnInfo.Enabled = true;

        }


        private void btnInfo_Click(object sender, EventArgs e)
        {
            using (BookInfoForm frm = new BookInfoForm(BookData.BookID))
            {
                frm.ShowDialog();
            }
        }

        private void btnAddLoan_Click(object sender, EventArgs e)
        {
            using (LoanEditorForm frm = new LoanEditorForm(BookData.BookID,true))
            {
                frm.ShowDialog();
            }
        }
    }
}

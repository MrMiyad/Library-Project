using LibraryManagment.UI.Book_Copies.Controls;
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

namespace LibraryManagment.UI.Books.Forms
{
    public partial class BookInfoForm : Form
    {
    
        private int? _BookID = null;

 
        public BookInfoForm(int BookID)
        {
            InitializeComponent();

            HeaderMovmentHelper MovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += MovementHelper.pnlContent_MouseDown;

            _BookID = BookID;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BookInfoForm_Load(object sender, EventArgs e)
        {
            bookInfoControl1.LoadInfo(_BookID);
        }
    }
}

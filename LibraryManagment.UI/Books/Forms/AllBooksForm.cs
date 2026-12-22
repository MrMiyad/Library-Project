using LibraryManagment.UI.Books.Controls;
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
    public partial class AllBooksForm : Form
    {
        public AllBooksForm()
        {
            InitializeComponent();

            HeaderMovmentHelper MovementHelper = new HeaderMovmentHelper(this);
            pnlHeader.MouseDown += MovementHelper.pnlContent_MouseDown;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AllBooksForm_Load(object sender, EventArgs e)
        {
            flowpnl.Controls.Clear();
            flowpnl.AutoScroll = true;
            flowpnl.FlowDirection = FlowDirection.LeftToRight;

            var BookCards = BLL.BookService.GetAllBookCards();

            foreach(var BookData in BookCards)
            {
                flowpnl.Controls.Add(new BookControl(BookData));
            }
        }
    }
}

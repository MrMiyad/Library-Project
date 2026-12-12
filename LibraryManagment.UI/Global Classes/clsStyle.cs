using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagment.UI.Global_Classes
{
    public class clsStyle
    {
        public static void StyleDataGridView(DataGridView dataGridview)
        {
            var d = dataGridview;

            d.BorderStyle = BorderStyle.None;
            d.BackgroundColor = Color.White;
            d.RowHeadersVisible = false;
            d.AllowUserToAddRows = false;
            d.AllowUserToResizeColumns = false;
            d.AllowUserToDeleteRows = false;
            d.AllowUserToResizeRows = false;
            d.MultiSelect = false;
            d.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            d.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            d.EnableHeadersVisualStyles = false;
            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(35, 45, 65);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            d.ColumnHeadersHeight = 40;
            d.RowTemplate.Height = 35;
            d.DefaultCellStyle.Font = new Font("Segoe UI", 14);
            d.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 235, 250);
            d.DefaultCellStyle.SelectionForeColor = Color.Black;
            d.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

    }
}

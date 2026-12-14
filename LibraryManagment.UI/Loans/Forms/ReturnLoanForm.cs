using LibraryManagment.DTO;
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
    public partial class ReturnLoanForm : Form
    {
        private int _LoanID;

        private FineDTO _FineDTO;
        private LoanDTO _LoanData;
        private bool IsLate;
        public ReturnLoanForm(int LoanID)
        {
            InitializeComponent();
            _LoanID= LoanID;
            Global.HeaderMovmentHelper headerMovmentHelper = new Global.HeaderMovmentHelper(this);
            pnlHeader.MouseDown += headerMovmentHelper.pnlContent_MouseDown;
        }

<<<<<<< HEAD
        public ReturnLoanForm(int ? customerID)
        {
            InitializeComponent();
        }
=======
        //public ReturnLoanForm(int ? customerID)
        //{
        //    InitializeComponent();
        //    CustomerID =  customerID;
        //}
>>>>>>> 6dd0059 (feat: add log event and update user password security)

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void CalculateTotalDays()
        {
            DateTime ReturnDate=cbIsDateManual.Checked?dtpReturnDate.Value:DateTime.Now;
            int LateReturnDays = (ReturnDate - _LoanData.DueDate).Days;

            if(LateReturnDays <= 0)
            {
                lblDays.ForeColor= Color.Green;
                lblFee.ForeColor = Color.Green;
                lblFee.Text = "0";
                lblNewFineAlert.Visible = false;
                lblDays.Text = "Book Is Not Overdue";
                IsLate = false;
            }
            else
            {
                lblDays.Text= LateReturnDays.ToString();
                lblDays.ForeColor= Color.Red;
                lblNewFineAlert.Visible = true;
                decimal TotalFee = (LateReturnDays * Global.clsGlobal.FeePerDay);
                lblFee.Text = TotalFee.ToString();

                _FineDTO = new FineDTO();
                _FineDTO.Amount= TotalFee;
                _FineDTO.FineStatus = DTO.Enums.FineStatus.Paid;
                _FineDTO.PaidUserID = Global.clsGlobal.CurrentUser.UserID;
                _FineDTO.LoanID = _LoanID;
                _FineDTO.PayDate = DateTime.Now;
                _FineDTO.CreatedAt= DateTime.Now;
                _FineDTO.Reason = $"Book Is Overdue By {LateReturnDays} Days";
                IsLate = true;
            }

         

        }

        private void ReturnLoanForm_Load(object sender, EventArgs e)
        {

             _LoanData = BLL.LoanService.GetLoanByID(_LoanID);
            if(_LoanData == null)
            {
                MessageBox.Show("Error While Loading Loan Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            loanSummeryControl1.LoadLoanData(_LoanData);
            loanSummeryControl1.Enabled = true;
            CalculateTotalDays();

        }

        private void dtpReturnDate_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotalDays();
        }

        private void cbIsDateManual_CheckedChanged(object sender, EventArgs e)
        {
            dtpReturnDate.Visible = cbIsDateManual.Checked;
            CalculateTotalDays();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren()) return;

            if(MessageBox.Show("This Loan Will Be Marked As Returned Are You Sure ?","Confirm",
                MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.No)
                  return;

            _LoanData.ReturnDate = cbIsDateManual.Checked ? DateTime.Now : dtpReturnDate.Value;

            if(BLL.LoanService.UpdateLoan(_LoanData))
            {
                if(IsLate&&_FineDTO!=null)
                {
                    BLL.FineService.CreateFine(_FineDTO);
                }
                MessageBox.Show("Book Returned Successfully", "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                return;
            }
            else
            {
                MessageBox.Show("Error While Update Loan Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }      
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Form frm=new Fines.Forms.FineEditorForm(_LoanID,true))
            {
                frm.ShowDialog();
            }
        }

        private void dtpReturnDate_Validating(object sender, CancelEventArgs e)
        {
            if(dtpReturnDate.Value<_LoanData.BorrowDate)
            {
                errorProvider.SetError(dtpReturnDate, "Invalid Return Date (ReturnDate < BorrowDate)");
                e.Cancel= true;
            }
            else
            {
                errorProvider.SetError(dtpReturnDate, null);
                e.Cancel = false;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smart_Library.PLL
{
    public partial class frmBorrows : Form
    {
        public frmBorrows()
        {
            InitializeComponent();
        }

        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        BLL.UserClass uc = new BLL.UserClass();

        private void frmBorrows_Load(object sender, EventArgs e)
        {
            //Load Data
            DAL.LoadTable("Borrows", DGV);

            //load cmb in form (BookName,MemberName,BookStatus)
            DAL.FillComboBox(cmbBookName, "Books", "BookName", "BookID", null);
            DAL.FillComboBox(cmbMemberName, "Members", "MemberName", "MemberID", null);
            DAL.FillComboBox(cmbBorrowStatus, "BorrowStatuss", "BorrowStatusName", "BorrowStatusID", null);
            cmbBookName.SelectedIndex = -1;
            cmbMemberName.SelectedIndex = -1;
            cmbBorrowStatus.SelectedIndex = -1;

            //
        }

      
    }
}

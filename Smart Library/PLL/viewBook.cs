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
    public partial class viewBook : Form
    {
        public viewBook()
        {
            InitializeComponent();
        }
        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        BLL.UserClass uc = new BLL.UserClass();
        private void viewBook_Load(object sender, EventArgs e)
        {
            DAL.LoadTable("Books", DGV);

            //Make Search by name is Default
            cmbSearch.SelectedIndex = 1;   //search by name
          

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            //search data 
            uc.SearchBooks(this);
 
            //count data
            lblResult.Text = DGV.Rows.Count.ToString();

            //clear txtSearch
            txtSearch.Clear();
            txtSearch.Focus();

        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            //print Data
            //PLL.frmBookVeiwReport xx = new frmBookVeiwReport();
            //xx.Show();
            //xx.WindowState = FormWindowState.Maximized;
        }
    }
}

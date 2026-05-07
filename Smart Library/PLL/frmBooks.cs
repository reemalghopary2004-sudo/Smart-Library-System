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
    public partial class frmBooks : Form
    {
        public frmBooks()
        {
            InitializeComponent();
        }
        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        BLL.UserClass uc = new BLL.UserClass();

        private void btnNew_Click(object sender, EventArgs e)
        {
            uc.Add_new(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            uc.Save_Data(this);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            uc.UpdateData(this);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            uc.Delete_Data(this);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PLL.viewBook vb = new PLL.viewBook();
            vb.Show();

        }

        private void btnAddCat_Click(object sender, EventArgs e)
        {
            frmCategory fc = new frmCategory();
            fc.ShowDialog();
          
        }

        private void btnAddShelf_Click(object sender, EventArgs e)
        {
            

            frmShelfs fc = new frmShelfs();
            fc.ShowDialog();
         
        }

        private void frmBooks_Load(object sender, EventArgs e)
        {
            DAL.LoadTable("Books", DGV);
            DAL.FillComboBox(cbxBookShelf, "Shelfs", "ShelfName", "ShelfID", null);
            DAL.FillComboBox(cbxBookCat, "Category", "CatName", "CatID", null);
            cbxBookCat.SelectedIndex = -1;
            cbxBookShelf.SelectedIndex = -1;
            lblResult.Text = DGV.Rows.Count.ToString();//show count rows in the frmBook

        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            uc.CellDGV(this);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            tImerClock.Text = DateTime.Now.ToString("hh:mm:ss");
        }
    }
}

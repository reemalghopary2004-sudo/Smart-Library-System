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
    public partial class frmShelfs : Form
    {
        public frmShelfs()
        {
            InitializeComponent();
        }
        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        BLL.UserClass uc = new BLL.UserClass();


        private void frmShelfs_Load(object sender, EventArgs e)
        {
            DAL.LoadTable("Shelfs", DGV);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            uc.Add_new(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            uc.Save_Data_Shelfs(this);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            uc.UpdateDataSlelfs(this);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            uc.Delete_Data_Shelfs(this);
        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            uc.CellDGVShlfs(this);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}

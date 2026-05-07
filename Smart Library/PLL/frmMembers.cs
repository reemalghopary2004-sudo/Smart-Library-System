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
    public partial class frmMembers : Form
    {
        public frmMembers()
        {
            InitializeComponent();
        }
        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        BLL.UserClass uc = new BLL.UserClass();

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                uc.Add_new_Member(this);
            }catch(Exception ex) 
            {
            
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
              uc.Save_Data_Members(this);
            }catch(Exception ex) 
            {
             MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                uc.UpdateDataMembers(this);
            }catch(Exception ex) 
            {
             MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                uc.Delete_Data_Members(this);
            }catch(Exception ex) 
            {
             MessageBox.Show("لم يتم الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PLL.viewMember vm = new viewMember();
            vm.Show();
        }

        private void dtpMemberAge_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txtMemberAge.Text = DAL.GetPrintAge(dtpMemberAge.Value, DateTime.Now.Date);
            }
            catch
            {

            }
        }

        private void frmMembers_Load(object sender, EventArgs e)
        {
            //show DateTime in Result lable
            tImerClock.Text = DateTime.Now.ToString("HH:mm:ss");


            //load data
            DAL.LoadTable("Members", DGV);
        }

        private void DGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            uc.CellDGV(this);
        }
    }
}

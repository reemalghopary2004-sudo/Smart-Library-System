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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        PLL.frmBooks fb;
        PLL.frmMembers fm;
        PLL.frmShelfs fs;
        PLL.frmCategory fc;
        PLL.viewBook vb;
        PLL.viewMember vm;
        PLL.frmUsers fu;
        PLL.frmPropietyUsers fpu;
        PLL.frmBorrows fbb;




        private void managementBooks_Click(object sender, EventArgs e)
        {
            if (fb == null || fb.IsDisposed)
            {
                fb = new frmBooks();
                fb.Show();
            }
            else
            {
                if (fb.WindowState == FormWindowState.Minimized)
                {
                    fb.WindowState = FormWindowState.Normal;
                }
                fb.Activate();
                fb.BringToFront();
            }
          

            //PLL.frmBooks xx = new frmBooks();
            //xx.MdiParent = this;
            //xx.Show();
        }

        private void managementmember_Click(object sender, EventArgs e)
        {
            if (fm == null || fm.IsDisposed)
            {
                fm = new frmMembers();
                fm.Show();
            }
            else
            {
                if (fm.WindowState == FormWindowState.Minimized)
                {
                    fm.WindowState = FormWindowState.Normal;
                }
                fm.Activate();
                fm.BringToFront();
            }
          
        }

        private void managementCategory_Click(object sender, EventArgs e)
        {
            if (fc == null || fc.IsDisposed)
            {
                fc = new frmCategory();
                fc.Show();
            }
            else
            {
                if (fc.WindowState == FormWindowState.Minimized)
                {
                    fc.WindowState = FormWindowState.Normal;
                }
                fc.Activate();
                fc.BringToFront();
            }
          
        }

        private void managementSelf_Click(object sender, EventArgs e)
        {
            if (fs == null || fs.IsDisposed)
            {
                fs = new frmShelfs();
                fs.Show();
            }
            else
            {
                if (fs.WindowState == FormWindowState.Minimized)
                {
                    fs.WindowState = FormWindowState.Normal;
                }
                fs.Activate();
                fs.BringToFront();
            }
          
        }

        private void closeSystem_Click(object sender, EventArgs e)
        {
            DialogResult mb = MessageBox.Show("تأكيد", "هل تود الخروج فعلا", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
            if (mb == DialogResult.OK)
                Application.Exit();
        }

        private void managementUsers_Click(object sender, EventArgs e)
        {
            if (fu == null || fu.IsDisposed)
            {
                fu = new frmUsers();
                fu.Show();
            }
            else
            {
                if (fu.WindowState == FormWindowState.Minimized)
                {
                    fu.WindowState = FormWindowState.Normal;
                }
                fu.Activate();
                fu.BringToFront();
            }
        }

        private void UserProperity_Click(object sender, EventArgs e)
        {
            if (fpu == null || fpu.IsDisposed)
            {
                fpu = new frmPropietyUsers();
                fpu.Show();
            }
            else
            {
                if (fpu.WindowState == FormWindowState.Minimized)
                {
                    fpu.WindowState = FormWindowState.Normal;
                }
                fpu.Activate();
                fpu.BringToFront();
            }
        }

        private void returnBooks_Click(object sender, EventArgs e)
        {
            if (fbb == null || fbb.IsDisposed) // اذا كانت غير معروضه اعرضها 
            {
                fbb = new frmBorrows();
                fbb.Show();
            }
            else
            {
                if (fbb.WindowState == FormWindowState.Minimized) //وواذا معروضه وكانت صغيرة كبرها وعملت له تنشيط
                {
                    fbb.WindowState = FormWindowState.Normal;
                }
                fbb.Activate();
                fbb.BringToFront();
            }

        }
        

      


    }
}

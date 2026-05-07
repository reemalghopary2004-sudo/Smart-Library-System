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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        BLL.UserClass uc = new BLL.UserClass();

        private void btnLogin_Click(object sender, EventArgs e)
        {
            uc.Login(this);  
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            uc.clearToolfrmLogin(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

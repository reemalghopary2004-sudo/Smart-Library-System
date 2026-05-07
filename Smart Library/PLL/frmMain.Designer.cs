namespace Smart_Library.PLL
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.booksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.managementBooks = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.managementmember = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.managementCategory = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.managementSelf = new System.Windows.Forms.ToolStripMenuItem();
            this.managmentUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.managementUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.UserProperity = new System.Windows.Forms.ToolStripMenuItem();
            this.returnBooks = new System.Windows.Forms.ToolStripMenuItem();
            this.showAllBooksAndMember = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripTextBox2 = new System.Windows.Forms.ToolStripMenuItem();
            this.التقاريرToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.booksToolStripMenuItem,
            this.managmentUsers,
            this.returnBooks,
            this.showAllBooksAndMember,
            this.toolStripTextBox2,
            this.closeSystem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(1144, 58);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // booksToolStripMenuItem
            // 
            this.booksToolStripMenuItem.BackColor = System.Drawing.Color.Khaki;
            this.booksToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managementBooks,
            this.toolStripSeparator1,
            this.managementmember,
            this.toolStripSeparator2,
            this.managementCategory,
            this.toolStripSeparator3,
            this.managementSelf});
            this.booksToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("booksToolStripMenuItem.Image")));
            this.booksToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.booksToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.Olive;
            this.booksToolStripMenuItem.Name = "booksToolStripMenuItem";
            this.booksToolStripMenuItem.Size = new System.Drawing.Size(189, 54);
            this.booksToolStripMenuItem.Text = "المدخلات الأساسية";
            // 
            // managementBooks
            // 
            this.managementBooks.Image = ((System.Drawing.Image)(resources.GetObject("managementBooks.Image")));
            this.managementBooks.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.managementBooks.Name = "managementBooks";
            this.managementBooks.Size = new System.Drawing.Size(196, 56);
            this.managementBooks.Text = "إدارة الكتب";
            this.managementBooks.Click += new System.EventHandler(this.managementBooks_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // managementmember
            // 
            this.managementmember.Image = ((System.Drawing.Image)(resources.GetObject("managementmember.Image")));
            this.managementmember.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.managementmember.Name = "managementmember";
            this.managementmember.Size = new System.Drawing.Size(196, 56);
            this.managementmember.Text = "إدارة الاعضاء";
            this.managementmember.Click += new System.EventHandler(this.managementmember_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(193, 6);
            // 
            // managementCategory
            // 
            this.managementCategory.Name = "managementCategory";
            this.managementCategory.Size = new System.Drawing.Size(100, 27);
            this.managementCategory.Text = "إدارة الاصناف";
            this.managementCategory.Click += new System.EventHandler(this.managementCategory_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(193, 6);
            // 
            // managementSelf
            // 
            this.managementSelf.Name = "managementSelf";
            this.managementSelf.Size = new System.Drawing.Size(196, 56);
            this.managementSelf.Text = "إدارة الرفوف";
            this.managementSelf.Click += new System.EventHandler(this.managementSelf_Click);
            // 
            // managmentUsers
            // 
            this.managmentUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.managmentUsers.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.managementUsers,
            this.UserProperity});
            this.managmentUsers.Image = ((System.Drawing.Image)(resources.GetObject("managmentUsers.Image")));
            this.managmentUsers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.managmentUsers.Name = "managmentUsers";
            this.managmentUsers.Size = new System.Drawing.Size(238, 54);
            this.managmentUsers.Text = "إدارة الموظفين وصلاحيتهم";
            // 
            // managementUsers
            // 
            this.managementUsers.Image = ((System.Drawing.Image)(resources.GetObject("managementUsers.Image")));
            this.managementUsers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.managementUsers.Name = "managementUsers";
            this.managementUsers.Size = new System.Drawing.Size(236, 56);
            this.managementUsers.Text = "إدارة الموظفين";
            this.managementUsers.Click += new System.EventHandler(this.managementUsers_Click);
            // 
            // UserProperity
            // 
            this.UserProperity.Image = ((System.Drawing.Image)(resources.GetObject("UserProperity.Image")));
            this.UserProperity.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.UserProperity.Name = "UserProperity";
            this.UserProperity.Size = new System.Drawing.Size(236, 56);
            this.UserProperity.Text = "صلاحيات الموظفين";
            this.UserProperity.Click += new System.EventHandler(this.UserProperity_Click);
            // 
            // returnBooks
            // 
            this.returnBooks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.returnBooks.Image = ((System.Drawing.Image)(resources.GetObject("returnBooks.Image")));
            this.returnBooks.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.returnBooks.Name = "returnBooks";
            this.returnBooks.Size = new System.Drawing.Size(179, 54);
            this.returnBooks.Text = "إعارة وإرجاع كتاب";
            this.returnBooks.Click += new System.EventHandler(this.returnBooks_Click);
            // 
            // showAllBooksAndMember
            // 
            this.showAllBooksAndMember.BackColor = System.Drawing.Color.Khaki;
            this.showAllBooksAndMember.Image = ((System.Drawing.Image)(resources.GetObject("showAllBooksAndMember.Image")));
            this.showAllBooksAndMember.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showAllBooksAndMember.Name = "showAllBooksAndMember";
            this.showAllBooksAndMember.Size = new System.Drawing.Size(114, 54);
            this.showAllBooksAndMember.Text = "عـــرض";
            // 
            // toolStripTextBox2
            // 
            this.toolStripTextBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.toolStripTextBox2.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.التقاريرToolStripMenuItem});
            this.toolStripTextBox2.Name = "toolStripTextBox2";
            this.toolStripTextBox2.Size = new System.Drawing.Size(65, 54);
            this.toolStripTextBox2.Text = "التقارير";
            // 
            // التقاريرToolStripMenuItem
            // 
            this.التقاريرToolStripMenuItem.Name = "التقاريرToolStripMenuItem";
            this.التقاريرToolStripMenuItem.Size = new System.Drawing.Size(128, 26);
            this.التقاريرToolStripMenuItem.Text = "التقارير";
            // 
            // closeSystem
            // 
            this.closeSystem.BackColor = System.Drawing.Color.Khaki;
            this.closeSystem.Image = ((System.Drawing.Image)(resources.GetObject("closeSystem.Image")));
            this.closeSystem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.closeSystem.Name = "closeSystem";
            this.closeSystem.Size = new System.Drawing.Size(103, 54);
            this.closeSystem.Text = "خروج";
            this.closeSystem.Click += new System.EventHandler(this.closeSystem_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.Image = global::Smart_Library.Properties.Resources.Screenshot_2026_03_15_110046;
            this.pictureBox1.Location = new System.Drawing.Point(0, 58);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1144, 560);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 618);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.Name = "frmMain";
            this.Text = "frmMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStripMenuItem booksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem managementBooks;
        private System.Windows.Forms.ToolStripMenuItem managementmember;
        private System.Windows.Forms.ToolStripMenuItem managmentUsers;
        private System.Windows.Forms.ToolStripMenuItem managementUsers;
        private System.Windows.Forms.ToolStripMenuItem UserProperity;
        private System.Windows.Forms.ToolStripMenuItem returnBooks;
        private System.Windows.Forms.ToolStripMenuItem showAllBooksAndMember;
        private System.Windows.Forms.ToolStripMenuItem closeSystem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripTextBox managementCategory;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem managementSelf;
        private System.Windows.Forms.ToolStripMenuItem toolStripTextBox2;
        private System.Windows.Forms.ToolStripMenuItem التقاريرToolStripMenuItem;
    }
}
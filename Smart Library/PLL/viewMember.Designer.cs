namespace Smart_Library.PLL
{
    partial class viewMember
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DGV = new System.Windows.Forms.DataGridView();
            this.bookID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.catID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookPublication = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookPublicationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPrintData = new System.Windows.Forms.Button();
            this.btnShowData = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbSearch = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btrRefreach = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(712, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "عدد السجلات:";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblResult);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 505);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(882, 48);
            this.panel4.TabIndex = 5;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.ForeColor = System.Drawing.Color.DimGray;
            this.lblResult.Location = new System.Drawing.Point(686, 6);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(20, 28);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "0";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.DGV);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 155);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(882, 350);
            this.panel3.TabIndex = 2;
            // 
            // DGV
            // 
            this.DGV.AllowUserToAddRows = false;
            this.DGV.AllowUserToDeleteRows = false;
            this.DGV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.DGV.BackgroundColor = System.Drawing.Color.White;
            this.DGV.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bookID,
            this.bookName,
            this.catID,
            this.bookPublication,
            this.bookPublicationDate,
            this.bookStatus});
            this.DGV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGV.GridColor = System.Drawing.SystemColors.AppWorkspace;
            this.DGV.Location = new System.Drawing.Point(0, 0);
            this.DGV.Name = "DGV";
            this.DGV.ReadOnly = true;
            this.DGV.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.DGV.RowTemplate.Height = 26;
            this.DGV.Size = new System.Drawing.Size(882, 350);
            this.DGV.StandardTab = true;
            this.DGV.TabIndex = 5;
            // 
            // bookID
            // 
            this.bookID.DataPropertyName = "MemberID";
            this.bookID.HeaderText = "رقم_العضو";
            this.bookID.Name = "bookID";
            this.bookID.ReadOnly = true;
            // 
            // bookName
            // 
            this.bookName.DataPropertyName = "MemberName";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            this.bookName.DefaultCellStyle = dataGridViewCellStyle2;
            this.bookName.HeaderText = "الإسم_الكامل";
            this.bookName.Name = "bookName";
            this.bookName.ReadOnly = true;
            // 
            // catID
            // 
            this.catID.DataPropertyName = "MemberAddress";
            this.catID.HeaderText = "العنوان";
            this.catID.Name = "catID";
            this.catID.ReadOnly = true;
            // 
            // bookPublication
            // 
            this.bookPublication.DataPropertyName = "MemberPhone";
            this.bookPublication.HeaderText = "الهاتف";
            this.bookPublication.Name = "bookPublication";
            this.bookPublication.ReadOnly = true;
            // 
            // bookPublicationDate
            // 
            this.bookPublicationDate.DataPropertyName = "MemberRegistrationDate";
            this.bookPublicationDate.HeaderText = "تاريخ_تسجيل";
            this.bookPublicationDate.Name = "bookPublicationDate";
            this.bookPublicationDate.ReadOnly = true;
            // 
            // bookStatus
            // 
            this.bookStatus.DataPropertyName = "MemberDOB";
            this.bookStatus.HeaderText = "تاريخ_الميلاد";
            this.bookStatus.Name = "bookStatus";
            this.bookStatus.ReadOnly = true;
            // 
            // btnPrintData
            // 
            this.btnPrintData.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPrintData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintData.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPrintData.Location = new System.Drawing.Point(67, 29);
            this.btnPrintData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPrintData.Name = "btnPrintData";
            this.btnPrintData.Size = new System.Drawing.Size(120, 28);
            this.btnPrintData.TabIndex = 7;
            this.btnPrintData.Text = "طباعة";
            this.btnPrintData.UseVisualStyleBackColor = false;
            // 
            // btnShowData
            // 
            this.btnShowData.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnShowData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowData.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnShowData.Location = new System.Drawing.Point(193, 29);
            this.btnShowData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnShowData.Name = "btnShowData";
            this.btnShowData.Size = new System.Drawing.Size(120, 28);
            this.btnShowData.TabIndex = 7;
            this.btnShowData.Text = "عرض";
            this.btnShowData.UseVisualStyleBackColor = false;
            this.btnShowData.Click += new System.EventHandler(this.btnShowData_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnSearch.Location = new System.Drawing.Point(319, 29);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 28);
            this.btnSearch.TabIndex = 7;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtSearch.Location = new System.Drawing.Point(445, 29);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(224, 24);
            this.txtSearch.TabIndex = 1;
            // 
            // cmbSearch
            // 
            this.cmbSearch.FormattingEnabled = true;
            this.cmbSearch.Items.AddRange(new object[] {
            "رقم_العضو",
            "الإسم_الكامل",
            "العنوان",
            "الهاتف"});
            this.cmbSearch.Location = new System.Drawing.Point(686, 29);
            this.cmbSearch.Name = "cmbSearch";
            this.cmbSearch.Size = new System.Drawing.Size(162, 24);
            this.cmbSearch.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.Controls.Add(this.btrRefreach);
            this.panel2.Controls.Add(this.btnPrintData);
            this.panel2.Controls.Add(this.btnShowData);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.cmbSearch);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 63);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(882, 92);
            this.panel2.TabIndex = 3;
            // 
            // btrRefreach
            // 
            this.btrRefreach.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btrRefreach.BackgroundImage = global::Smart_Library.Properties.Resources.refresh_52px;
            this.btrRefreach.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btrRefreach.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btrRefreach.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btrRefreach.Location = new System.Drawing.Point(12, 25);
            this.btrRefreach.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btrRefreach.Name = "btrRefreach";
            this.btrRefreach.Size = new System.Drawing.Size(49, 35);
            this.btrRefreach.TabIndex = 7;
            this.btrRefreach.UseVisualStyleBackColor = false;
            this.btrRefreach.Click += new System.EventHandler(this.btrRefreach_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tajawal Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(345, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(198, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "بحث وعرض الأعضاء";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(882, 63);
            this.panel1.TabIndex = 4;
            // 
            // viewMember
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "viewMember";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.viewMember_Load);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label label2;
        public System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label lblResult;
        public System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.DataGridView DGV;
        public System.Windows.Forms.Button btnPrintData;
        public System.Windows.Forms.Button btnShowData;
        public System.Windows.Forms.Button btnSearch;
        public System.Windows.Forms.TextBox txtSearch;
        public System.Windows.Forms.ComboBox cmbSearch;
        public System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookID;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookName;
        private System.Windows.Forms.DataGridViewTextBoxColumn catID;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookPublication;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookPublicationDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookStatus;
        public System.Windows.Forms.Button btrRefreach;

    }
}
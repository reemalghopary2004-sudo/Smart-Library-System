namespace Smart_Library.PLL
{
    partial class viewBook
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnPrintData = new System.Windows.Forms.Button();
            this.btnShowData = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbSearch = new System.Windows.Forms.ComboBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.DGV = new System.Windows.Forms.DataGridView();
            this.bookID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.catID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookPublication = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookPublicationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookQuantiby = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.shelfID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblResult = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(878, 63);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tajawal Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(345, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "بحث وعرض الكتب";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.Controls.Add(this.btnPrintData);
            this.panel2.Controls.Add(this.btnShowData);
            this.panel2.Controls.Add(this.btnSearch);
            this.panel2.Controls.Add(this.txtSearch);
            this.panel2.Controls.Add(this.cmbSearch);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 63);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(878, 92);
            this.panel2.TabIndex = 0;
            // 
            // btnPrintData
            // 
            this.btnPrintData.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnPrintData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintData.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnPrintData.Location = new System.Drawing.Point(22, 29);
            this.btnPrintData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPrintData.Name = "btnPrintData";
            this.btnPrintData.Size = new System.Drawing.Size(135, 28);
            this.btnPrintData.TabIndex = 7;
            this.btnPrintData.Text = "طباعة";
            this.btnPrintData.UseVisualStyleBackColor = false;
            // 
            // btnShowData
            // 
            this.btnShowData.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnShowData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowData.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnShowData.Location = new System.Drawing.Point(163, 29);
            this.btnShowData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnShowData.Name = "btnShowData";
            this.btnShowData.Size = new System.Drawing.Size(135, 28);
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
            this.btnSearch.Location = new System.Drawing.Point(304, 29);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(135, 28);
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
            this.txtSearch.Size = new System.Drawing.Size(224, 25);
            this.txtSearch.TabIndex = 1;
            // 
            // cmbSearch
            // 
            this.cmbSearch.FormattingEnabled = true;
            this.cmbSearch.Items.AddRange(new object[] {
            "رقم_الكتاب",
            "إسم_الكتاب",
            "التصنيف",
            "حالة الكتاب",
            "الرف"});
            this.cmbSearch.Location = new System.Drawing.Point(686, 29);
            this.cmbSearch.Name = "cmbSearch";
            this.cmbSearch.Size = new System.Drawing.Size(162, 25);
            this.cmbSearch.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.DGV);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 155);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(878, 350);
            this.panel3.TabIndex = 0;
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
            this.bookStatus,
            this.bookPrice,
            this.bookQuantiby,
            this.shelfID});
            this.DGV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGV.GridColor = System.Drawing.SystemColors.AppWorkspace;
            this.DGV.Location = new System.Drawing.Point(0, 0);
            this.DGV.Name = "DGV";
            this.DGV.ReadOnly = true;
            this.DGV.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.DGV.RowTemplate.Height = 26;
            this.DGV.Size = new System.Drawing.Size(878, 350);
            this.DGV.StandardTab = true;
            this.DGV.TabIndex = 5;
            // 
            // bookID
            // 
            this.bookID.DataPropertyName = "BookID";
            this.bookID.HeaderText = "رقم_الكتاب";
            this.bookID.Name = "bookID";
            this.bookID.ReadOnly = true;
            // 
            // bookName
            // 
            this.bookName.DataPropertyName = "BookName";
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.bookName.DefaultCellStyle = dataGridViewCellStyle1;
            this.bookName.HeaderText = "إسم_الكتاب";
            this.bookName.Name = "bookName";
            this.bookName.ReadOnly = true;
            // 
            // catID
            // 
            this.catID.DataPropertyName = "CatID";
            this.catID.HeaderText = "التصنيف";
            this.catID.Name = "catID";
            this.catID.ReadOnly = true;
            // 
            // bookPublication
            // 
            this.bookPublication.DataPropertyName = "BookPublication";
            this.bookPublication.HeaderText = "دار النشر";
            this.bookPublication.Name = "bookPublication";
            this.bookPublication.ReadOnly = true;
            // 
            // bookPublicationDate
            // 
            this.bookPublicationDate.DataPropertyName = "BookPublicationDate";
            this.bookPublicationDate.HeaderText = "تاريخ_النشر";
            this.bookPublicationDate.Name = "bookPublicationDate";
            this.bookPublicationDate.ReadOnly = true;
            // 
            // bookStatus
            // 
            this.bookStatus.DataPropertyName = "BookStatus";
            this.bookStatus.HeaderText = "حالة_الكتاب";
            this.bookStatus.Name = "bookStatus";
            this.bookStatus.ReadOnly = true;
            // 
            // bookPrice
            // 
            this.bookPrice.DataPropertyName = "BookPrice";
            this.bookPrice.HeaderText = "السعر";
            this.bookPrice.Name = "bookPrice";
            this.bookPrice.ReadOnly = true;
            // 
            // bookQuantiby
            // 
            this.bookQuantiby.DataPropertyName = "BookQuantiby";
            this.bookQuantiby.HeaderText = "عدد_النسخ";
            this.bookQuantiby.Name = "bookQuantiby";
            this.bookQuantiby.ReadOnly = true;
            // 
            // shelfID
            // 
            this.shelfID.DataPropertyName = "ShelfID";
            this.shelfID.HeaderText = "الرف";
            this.shelfID.Name = "shelfID";
            this.shelfID.ReadOnly = true;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.lblResult);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 505);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(878, 43);
            this.panel4.TabIndex = 1;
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
            // viewBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 548);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.Name = "viewBook";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Load += new System.EventHandler(this.viewBook_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Button btnSearch;
        public System.Windows.Forms.Button btnPrintData;
        public System.Windows.Forms.Button btnShowData;
        public System.Windows.Forms.DataGridView DGV;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookID;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookName;
        public System.Windows.Forms.DataGridViewTextBoxColumn catID;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookPublication;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookPublicationDate;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookStatus;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookPrice;
        public System.Windows.Forms.DataGridViewTextBoxColumn bookQuantiby;
        public System.Windows.Forms.DataGridViewTextBoxColumn shelfID;
        public System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Panel panel2;
        public System.Windows.Forms.TextBox txtSearch;
        public System.Windows.Forms.ComboBox cmbSearch;
        public System.Windows.Forms.Panel panel3;
        public System.Windows.Forms.Panel panel4;
        public System.Windows.Forms.Label lblResult;
        public System.Windows.Forms.Label label2;

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Smart_Library.BLL
{
       
    
    class UserClass
    {
        int f = 3;
        PLL.frmMain fm = new PLL.frmMain();
        DAL.Data_Access_Layer DAL = new DAL.Data_Access_Layer();
        bool check = false;

        bool IsUpdate = false;
        DataTable dt = new DataTable();
        bool isLoaded = false;

           #region Login
        public void Login(PLL.frmLogin fl)
        {
            if (fl.txtUserNameLogin.Text == "" && fl.txtUserPasswordLogin.Text == "")
            {
                MessageBox.Show(" يجب عليك ادخال البيانات اولاً ");
            }
            else
            {
                if (f <= 0)
                {
                    MessageBox.Show("لقد استنفذت عدد مرات المحاوله");
                    fl.Close();
                }
                else
                {
                    check = DAL.loginuser(fl.txtUserNameLogin.Text, fl.txtUserPasswordLogin.Text);
                    if (check == true)
                    {

                        fl.Hide();
                        fm.ShowDialog();

                    }

                    else
                    {
                        MessageBox.Show("اسم المستخدم او كلمة المرور خاطئه حاول مره اخرى");
                        fl.txtUserNameLogin.Clear();
                        fl.txtUserPasswordLogin.Clear();
                        fl.txtUserNameLogin.Focus();
                        f--;

                    }
                }
            }
        }

        public void clearToolfrmLogin(PLL.frmLogin fl)
        {
            fl.txtUserNameLogin.Clear();
            fl.txtUserPasswordLogin.Clear();
        }

           #endregion

        #region frmBooks
        //**************************************************

        public static void Openn(PLL.frmBooks fb)
        {
            fb.txtBookID.Enabled = true;
            fb.txtBookName.Enabled = true;
            fb.cbxBookCat.Enabled = true;
            fb.txtBookPublication.Enabled = true;
            fb.dpPublicationDate.Enabled = true;
            fb.txtBookStatus.Enabled = true;
            fb.txtBookPrice.Enabled = true;
            fb.txtBookQuantiby.Enabled = true;
            fb.cbxBookShelf.Enabled = true;


        }
        //==========================================================

      public  static void Closee(PLL.frmBooks fb)
        {
            fb.txtBookID.Enabled = false;
            fb.txtBookName.Enabled = false;
            fb.cbxBookCat.Enabled = false;
            fb.txtBookPublication.Enabled = false;
            fb.dpPublicationDate.Enabled = false;
            fb.txtBookStatus.Enabled = false;
            fb.txtBookPrice.Enabled = false;
            fb.txtBookQuantiby.Enabled = false;
            fb.cbxBookShelf.Enabled = false;

        }
        //==========================================================

      public static void Clearr(PLL.frmBooks fb)
        {
            fb.txtBookID.Clear();
            fb.txtBookName.Clear();
            fb.cbxBookCat.SelectedIndex = -1;
            fb.txtBookPublication.Clear();
            fb.dpPublicationDate.MaxDate = DateTime.Today;
            fb.dpPublicationDate.Value = DateTime.Today;
            fb.txtBookStatus.Clear();
            fb.txtBookPrice.Clear();
            fb.txtBookQuantiby.Clear();
            fb.cbxBookShelf.SelectedIndex = -1;

        }
        //==========================================================


      public   void Add_new(PLL.frmBooks fb)
        {
            Clearr(fb);
            Openn(fb);
            fb.txtBookName.Focus();
            fb.txtBookID.Text = (DAL.maxno("BookID", "Books") + 1).ToString();
        }

      
        //==========================================================





       public void load_Date(PLL.frmBooks fb)
        {
            string sqlquery = "SELECT [BookID],[BookName],[CatID],[BookPublication],[BookPublicationDate],[BookStatus],[BookPrice],[BookQuantiby],[ShelfID] FROM [dbo].[Books]";
            DataTable dt = new DataTable();
            dt = DAL.ExecuteReader(sqlquery, null);
            fb.DGV.DataSource = dt;

        }
        //==========================================================



       public  void Save_Data(PLL.frmBooks fb)
        {
            try
            {
            bool SaveOk = false;
            string sqlquery = " ";
            if (fb.txtBookID.Text == "" || fb.txtBookName.Text == ""|| fb.txtBookPublication.Text == "" || fb.txtBookStatus.Text == "" || fb.txtBookPrice.Text == "")
            {
                MessageBox.Show("يجب عليك ادخال البيانات اولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else { 

                sqlquery = "INSERT INTO [dbo].[Books] ([BookID],[BookName],[CatID],[BookPublication],[BookPublicationDate],[BookStatus],[BookPrice],[BookQuantiby],[ShelfID] ) VALUES(@BookID,@BookName,@CatID,@BookPublication,@BookPublicationDate,@BookStatus,@BookPrice,@BookQuantiby,@ShelfID)";
         

                SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@BookID",fb.txtBookID.Text),
                        new SqlParameter("@BookName",fb.txtBookName.Text),
                         new SqlParameter("@CatID",fb.cbxBookCat.SelectedValue),
                         new SqlParameter("@BookPublication",fb.txtBookPublication.Text),
                        new SqlParameter("@BookPublicationDate",fb.dpPublicationDate.Value),
                        new SqlParameter("@BookStatus",fb.txtBookStatus.Text),
                        new SqlParameter("@BookPrice",fb.txtBookPrice.Text),
                        new SqlParameter("@BookQuantiby",fb.txtBookQuantiby.Text),
                        new SqlParameter("@ShelfID",fb.cbxBookShelf.SelectedValue),
                    };
            
                    SaveOk = DAL.ExecuteQuery(sqlquery, param);
                    if (SaveOk == true)
                    {
                        MessageBox.Show("تمت الاضافة بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clearr(fb);
                        Closee(fb);
                        load_Date(fb);
                    }
                    else
                    {
                        MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clearr(fb);
                        Closee(fb);
                    }
                }
            }

                catch (Exception ex)
                {
                    MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clearr(fb);
                    Closee(fb);
                }

        }
    
        

       public void UpdateData(PLL.frmBooks fb)
        {
            bool UpdateOk = false;
            string sqlquery = "";
            try
            {
                if (IsUpdate == true)
                {


                    sqlquery = "UPDATE [dbo].[Books] SET [BookName] = @BookName,[CatID] = @CatID,[BookPublication] = @BookPublication,[BookPublicationDate] = @BookPublicationDate,[BookStatus] =@BookStatus,[BookPrice] = @BookPrice,[BookQuantiby] =@BookQuantiby,[ShelfID] = @ShelfID  WHERE BookID = @BookID";
                    SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@BookID",fb.txtBookID.Text),
                new SqlParameter("@BookName",fb.txtBookName.Text),
                new SqlParameter("@CatID",fb.cbxBookCat.SelectedValue),
                new SqlParameter("@BookPublication",fb.txtBookPublication.Text),
                new SqlParameter("@BookPublicationDate",fb.dpPublicationDate.Value),
                new SqlParameter("@BookStatus",fb.txtBookStatus.Text),
                new SqlParameter("@BookPrice",fb.txtBookPrice.Text),
                new SqlParameter("@BookQuantiby",fb.txtBookQuantiby.Text),
                new SqlParameter("@ShelfID",fb.cbxBookShelf.Text),
                        };


                    UpdateOk = DAL.ExecuteQuery(sqlquery, param);
                    if (UpdateOk == true)
                    {
                        MessageBox.Show("تم التعديل بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clearr(fb);
                        Closee(fb);
                        load_Date(fb);
                    }
                    else
                    {
                        MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Clearr(fb);
                        Closee(fb);

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }






        //==========================================================


      public  void Delete_Data(PLL.frmBooks fb)
        {
            bool DeleteOk = false;
            string sqlquery = "";
            try
            {

                if (DeleteOk = MessageBox.Show("هل تريد حذف السجل", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (DeleteOk == true)
                    {
                        sqlquery = "DELETE FROM Books WHERE BookID=@id";
                        SqlParameter[] pa = new SqlParameter[]
                        {
                            new SqlParameter("@id",fb.txtBookID.Text)
                        };
                        DeleteOk = DAL.ExecuteQuery(sqlquery, pa);
                        if (DeleteOk == true)
                        {
                            MessageBox.Show("تم الحذف بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Clearr(fb);
                            Closee(fb);
                            load_Date(fb);
                        }

                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        Closee(fb);
                        Clearr(fb);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("لم يتم الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }



        //==========================================================
      
     public  void CellDGV(PLL.frmBooks fb)
    {
         try
            {
                fb.txtBookID.Text = fb.DGV.SelectedRows[0].Cells[0].Value.ToString();
                fb.txtBookName.Text = fb.DGV.SelectedRows[0].Cells[1].Value.ToString();
                fb.cbxBookCat.Text = fb.DGV.SelectedRows[0].Cells[2].Value.ToString();
                fb.txtBookPublication.Text = fb.DGV.SelectedRows[0].Cells[3].Value.ToString();
                fb.dpPublicationDate.Text = fb.DGV.SelectedRows[0].Cells[4].Value.ToString();
                fb.txtBookStatus.Text = fb.DGV.SelectedRows[0].Cells[5].Value.ToString();
                fb.txtBookPrice.Text = fb.DGV.SelectedRows[0].Cells[6].Value.ToString();
                fb.txtBookQuantiby.Text = fb.DGV.SelectedRows[0].Cells[7].Value.ToString();
                fb.cbxBookShelf.Text = fb.DGV.SelectedRows[0].Cells[7].Value.ToString();
                IsUpdate = true;
                Openn(fb);


            }
            catch (Exception ex)
            {
               // MessageBox.Show(ex.Message);
            }
    }



        #endregion
         
        #region viewBook
     public void SearchBooks(PLL.viewBook vb)
     {
         DataTable dt = new DataTable();
         SqlDataAdapter da = new SqlDataAdapter();
         dt.Clear();
         switch (vb.cmbSearch.SelectedIndex)
         {
             case 0://BookID
                 da = new SqlDataAdapter("SELECT * FROM Books WHERE (BookID = " + vb.txtSearch.Text + ")", DAL.con);
                 break;

             case 1://BookName
                 da = new SqlDataAdapter("SELECT * FROM Books WHERE (BookName like N'% " + vb.txtSearch.Text + "%')", DAL.con);
                 break;

             case 2://BookCatID
                 da = new SqlDataAdapter("SELECT * FROM Books WHERE (CatID = " + vb.txtSearch.Text + ")", DAL.con);
                 break;

             case 3 ://BookStatus
                 da = new SqlDataAdapter("SELECT * FROM Books WHERE (BookStatus = " + vb.txtSearch.Text + ")", DAL.con);
                 break;

             case 4://BookShelf
                 da = new SqlDataAdapter("SELECT * FROM Books WHERE (ShelfID = " + vb.txtSearch.Text + ")", DAL.con);
                 break;
         }
         da.Fill(dt);
         vb.DGV.DataSource = dt;
     }
        #endregion


        #region frmShelf

     public static void Openn(PLL.frmShelfs xx)
     {
         xx.txtShelfID.Enabled = true;
         xx.txtShelfName.Enabled = true;
     }
     public static void Closee(PLL.frmShelfs xx)
     {
         xx.txtShelfID.Enabled = false;
         xx.txtShelfName.Enabled = false;
      
     }
     //==========================================================

     public static void Clearr(PLL.frmShelfs xx)
     {
         xx.txtShelfID.Clear();
         xx.txtShelfName.Clear();
     }
     //==========================================================


     public void Add_new(PLL.frmShelfs xx)
     {
         Clearr(xx);
         Openn(xx);
         xx.txtShelfName.Focus();
         xx.txtShelfID.Text = (DAL.maxno("ShelfID", "Shelfs") + 1).ToString();
     }


     //==========================================================





     public void Load_Date_Shelfs(PLL.frmShelfs xx)
     {
         string sqlquery = "SELECT [ShelfID],[ShelfName] FROM [dbo].[Shelfs]";
         DataTable dt = new DataTable();
         dt = DAL.ExecuteReader(sqlquery, null);
         xx.DGV.DataSource = dt;

     }
     //==========================================================



     public void Save_Data_Shelfs(PLL.frmShelfs xx)
     {
         try
         {
             bool SaveOk = false;
             string sqlquery = " ";
             if (xx.txtShelfID.Text == "" || xx.txtShelfName.Text == "")
             {
                 MessageBox.Show("يجب عليك ادخال البيانات اولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 return;
             }
             else
             {

                 sqlquery = "INSERT INTO [dbo].[Shelfs] ([ShelfID],[ShelfName] ) VALUES(@ShelfID,@ShelfName)";


                 SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@ShelfID",xx.txtShelfID.Text),
                        new SqlParameter("@ShelfName",xx.txtShelfName.Text),
                    };

                 SaveOk = DAL.ExecuteQuery(sqlquery, param);
                 if (SaveOk == true)
                 {
                     MessageBox.Show("تمت الاضافة بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                     Load_Date_Shelfs(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                 }
             }
         }

         catch (Exception ex)
         {
             MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
             Clearr(xx);
             Closee(xx);
         }

     }



     public void UpdateDataSlelfs(PLL.frmShelfs xx)
     {
         bool UpdateOk = false;
         string sqlquery = "";
         try
         {
             if (IsUpdate == true)
             {


                 sqlquery = "UPDATE [dbo].[Shelfs] SET [ShelfName] = @ShelfName WHERE ShelfID = @ShelfID";
                 SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@ShelfID",xx.txtShelfID.Text),
                new SqlParameter("@ShelfName",xx.txtShelfName.Text),

                        };


                 UpdateOk = DAL.ExecuteQuery(sqlquery, param);
                 if (UpdateOk == true)
                 {
                     MessageBox.Show("تم التعديل بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                     Load_Date_Shelfs(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);

                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

         }
     }






     //==========================================================


     public void Delete_Data_Shelfs(PLL.frmShelfs xx)
     {
         bool DeleteOk = false;
         string sqlquery = "";
         try
         {

             if (DeleteOk = MessageBox.Show("هل تريد حذف السجل", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
             {
                 if (DeleteOk == true)
                 {
                     sqlquery = "DELETE FROM Shelfs WHERE ShelfID=@id";
                     SqlParameter[] pa = new SqlParameter[]
                        {
                            new SqlParameter("@id",xx.txtShelfID.Text)
                        };
                     DeleteOk = DAL.ExecuteQuery(sqlquery, pa);
                     if (DeleteOk == true)
                     {
                         MessageBox.Show("تم الحذف بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                         Clearr(xx);
                         Closee(xx);
                         Load_Date_Shelfs(xx);
                     }

                     else
                     {
                         return;
                     }
                 }
                 else
                 {
                     Closee(xx);
                     Clearr(xx);
                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
         }
     }

     public void CellDGVShlfs(PLL.frmShelfs xx)
     {
         try
         {
             xx.txtShelfID.Text = xx.DGV.SelectedRows[0].Cells[0].Value.ToString();
             xx.txtShelfName.Text = xx.DGV.SelectedRows[0].Cells[1].Value.ToString();
             IsUpdate = true;
             Openn(xx);


         }
         catch (Exception ex)
         {
             // MessageBox.Show(ex.Message);
         }
     }

        #endregion


        #region category
     public static void Openn(PLL.frmCategory xx)
     {
         xx.txtCatNo.Enabled = true;
         xx.txtCatName.Enabled = true;
     }
     public static void Closee(PLL.frmCategory xx)
     {
         xx.txtCatNo.Enabled = false;
         xx.txtCatName.Enabled = false;

     }
     //==========================================================

     public static void Clearr(PLL.frmCategory xx)
     {
         xx.txtCatNo.Clear();
         xx.txtCatName.Clear();
     }
     //==========================================================


     public void Add_new_Category(PLL.frmCategory xx)
     {
         Clearr(xx);
         Openn(xx);
         xx.txtCatName.Focus();
         xx.txtCatNo.Text = (DAL.maxno("CatID", "Category") + 1).ToString();
     }


     //==========================================================





     public void Load_Date_Category(PLL.frmCategory xx)
     {
         string sqlquery = "SELECT [CatID],[CatName] FROM [dbo].[Category]";
         DataTable dt = new DataTable();
         dt = DAL.ExecuteReader(sqlquery, null);
         xx.DGV.DataSource = dt;

     }
     //==========================================================



     public void Save_Data_Category(PLL.frmCategory xx)
     {
         try
         {
             bool SaveOk = false;
             string sqlquery = " ";
             if (xx.txtCatNo.Text == "" || xx.txtCatName.Text == "")
             {
                 MessageBox.Show("يجب عليك ادخال البيانات اولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 return;
             }
             else
             {

                 sqlquery = "INSERT INTO [dbo].[Category] ([CatID],[CatName] ) VALUES(@No,@Name)";


                 SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@No",xx.txtCatNo.Text),
                        new SqlParameter("@Name",xx.txtCatName.Text),
                    };

                 SaveOk = DAL.ExecuteQuery(sqlquery, param);
                 if (SaveOk == true)
                 {
                     MessageBox.Show("تمت الاضافة بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                     Load_Date_Category(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                 }
             }
         }

         catch (Exception ex)
         {
             MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
             Clearr(xx);
             Closee(xx);
         }

     }



     public void UpdateDataCategory(PLL.frmCategory xx)
     {
         bool UpdateOk = false;
         string sqlquery = "";
         try
         {
             if (IsUpdate == true)
             {


                 sqlquery = "UPDATE [dbo].[Category] SET [CatName] = @Name WHERE CatID = @ID";
                 SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@ID",xx.txtCatNo.Text),
                new SqlParameter("@Name",xx.txtCatName.Text),

                        };


                 UpdateOk = DAL.ExecuteQuery(sqlquery, param);
                 if (UpdateOk == true)
                 {
                     MessageBox.Show("تم التعديل بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);
                     Load_Date_Category(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     Clearr(xx);
                     Closee(xx);

                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

         }
     }






     //==========================================================


     public void Delete_Data_Category(PLL.frmCategory xx)
     {
         bool DeleteOk = false;
         string sqlquery = "";
         try
         {

             if (DeleteOk = MessageBox.Show("هل تريد حذف السجل", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
             {
                 if (DeleteOk == true)
                 {
                     sqlquery = "DELETE FROM Category WHERE CatID=@ID";
                     SqlParameter[] pa = new SqlParameter[]
                        {
                            new SqlParameter("@ID",xx.txtCatNo.Text)
                        };
                     DeleteOk = DAL.ExecuteQuery(sqlquery, pa);
                     if (DeleteOk == true)
                     {
                         MessageBox.Show("تم الحذف بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                         Clearr(xx);
                         Closee(xx);
                         Load_Date_Category(xx);
                     }

                     else
                     {
                         return;
                     }
                 }
                 else
                 {
                     Closee(xx);
                     Clearr(xx);
                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
         }
     }

     public void CellDGVCategory(PLL.frmCategory xx)
     {
         try
         {
             xx.txtCatNo.Text = xx.DGV.SelectedRows[0].Cells[0].Value.ToString();
             xx.txtCatName.Text = xx.DGV.SelectedRows[0].Cells[1].Value.ToString();
             IsUpdate = true;
             Openn(xx);


         }
         catch (Exception ex)
         {
             // MessageBox.Show(ex.Message);
         }
     }

        #endregion

        #region Member
     public static void OpennMembers(PLL.frmMembers xx)
     {
         xx.txtMemberID.Enabled = true;
         xx.txtMemberFullName.Enabled = true;
         xx.txtMemberAddress.Enabled = true;
         xx.txtMemberPhone.Enabled = true;
         xx.dtpMemberReqistraionDate.Enabled = true;
         xx.dtpMemberAge.Enabled = true;
     }

     //==========================================================

     public static void CloseeToolMember(PLL.frmMembers xx)
     {
         xx.txtMemberID.Enabled = false;
         xx.txtMemberFullName.Enabled = false;
         xx.txtMemberAddress.Enabled = false;
         xx.txtMemberPhone.Enabled = false;
         xx.dtpMemberReqistraionDate.Enabled = false;
         xx.dtpMemberAge.Enabled = false;
     }
     //==========================================================

     public static void ClearrToolMember(PLL.frmMembers xx)
     {
         xx.txtMemberID.Clear();
         xx.txtMemberFullName.Clear();
         xx.txtMemberAddress.Clear();
         xx.txtMemberPhone.Clear();
         xx.dtpMemberReqistraionDate.MaxDate = DateTime.Today;
         xx.dtpMemberReqistraionDate.Value = DateTime.Today;
         xx.dtpMemberAge.MaxDate = DateTime.Today;
         xx.dtpMemberAge.Value = DateTime.Today;
     }
     //==========================================================


     public void Add_new_Member(PLL.frmMembers xx)
     {
         ClearrToolMember(xx);
         OpennMembers(xx);
         xx.txtMemberFullName.Focus();
         xx.txtMemberID.Text = (DAL.maxno("MemberID", "Members") + 1).ToString();
     }


     //==========================================================





     public void load_Data_Member(PLL.frmMembers xx)
     {
         string sqlquery = "SELECT [MemberID],[MemberName],[MemberAddress],[MemberPhone],[MemberRegistrationDate],[MemberDOB]  FROM [dbo].[Members]";
         DataTable dt = new DataTable();
         dt = DAL.ExecuteReader(sqlquery, null);
         xx.DGV.DataSource = dt;

     }
     //==========================================================



     public void Save_Data_Members(PLL.frmMembers xx)
     {
         try
         {
             bool SaveOk = false;
             string sqlquery = " ";
             if (xx.txtMemberID .Text == "" || xx.txtMemberFullName.Text == "" || xx.txtMemberAddress.Text == "" || xx.dtpMemberReqistraionDate.Text == "" || xx.dtpMemberAge.Text == "")
             {
                 MessageBox.Show("يجب عليك ادخال البيانات اولا", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                 return;
             }
             else
             {

                 sqlquery = "INSERT INTO [dbo].[Members]([MemberID],[MemberName],[MemberAddress],[MemberPhone],[MemberRegistrationDate],[MemberDOB]) VALUES(@Id,@Name,@phone,@Address,@MemberRegistrationDate,@Age)";


                 SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@Id",xx.txtMemberID.Text),
                        new SqlParameter("@Name",xx.txtMemberFullName.Text),
                         new SqlParameter("@Address",xx.txtMemberAddress.Text),
                         new SqlParameter("@phone",xx.txtMemberPhone.Text),
                        new SqlParameter("@MemberRegistrationDate",xx.dtpMemberReqistraionDate.Value),
                          new SqlParameter("@Age",xx.dtpMemberAge.Value),
                    
                    };

                 SaveOk = DAL.ExecuteQuery(sqlquery, param);
                 if (SaveOk == true)
                 {
                     MessageBox.Show("تمت الاضافة بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     ClearrToolMember(xx);
                     CloseeToolMember(xx);
                     load_Data_Member(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     ClearrToolMember(xx);
                     CloseeToolMember(xx);
                 }
             }
         }

         catch (Exception ex)
         {
             MessageBox.Show("لم تتم الاضافة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
             ClearrToolMember(xx);
             CloseeToolMember(xx);
         }

     }



     public void UpdateDataMembers(PLL.frmMembers xx)
     {
         bool UpdateOk = false;
         string sqlquery = "";
         try
         {
             if (IsUpdate == true)
             {


                // sqlquery = "UPDATE [dbo].[Books] SET [BookName] = @BookName,[CatID] = @CatID,[BookPublication] = @BookPublication,[BookPublicationDate] = @BookPublicationDate,[BookStatus] =@BookStatus,[BookPrice] = @BookPrice,[BookQuantiby] =@BookQuantiby,[ShelfID] = @ShelfID  WHERE BookID = @BookID";
                 sqlquery = "UPDATE [dbo].[Members] SET [MemberName] = @Name,[MemberAddress] = @Address,[MemberPhone] = @Phone,[MemberRegistrationDate] = @MemberRegistrationDate,[MemberDOB] = @DOB WHERE MemberID = @ID ";
                 SqlParameter[] param = new SqlParameter[]
                     {
                        new SqlParameter("@ID",xx.txtMemberID.Text),
                        new SqlParameter("@Name",xx.txtMemberFullName.Text),
                        new SqlParameter("@Address",xx.txtMemberAddress.Text),
                        new SqlParameter("@Phone",xx.txtMemberPhone.Text),
                        new SqlParameter("@MemberRegistrationDate",xx.dtpMemberReqistraionDate.Value),
                        new SqlParameter("@DOB",xx.dtpMemberAge.Value),
                     };


                 UpdateOk = DAL.ExecuteQuery(sqlquery, param);
                 if (UpdateOk == true)
                 {
                     MessageBox.Show("تم التعديل بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     ClearrToolMember(xx);
                     CloseeToolMember(xx);
                     load_Data_Member(xx);
                 }
                 else
                 {
                     MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                     ClearrToolMember(xx);
                     CloseeToolMember(xx);

                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم التعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

         }
     }






     //==========================================================


     public void Delete_Data_Members(PLL.frmMembers xx)
     {
         bool DeleteOk = false;
         string sqlquery = "";
         try
         {

             if (DeleteOk = MessageBox.Show("هل تريد حذف السجل", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
             {
                 if (DeleteOk == true)
                 {
                     sqlquery = "DELETE FROM Members WHERE MemberID=@id";
                     SqlParameter[] pa = new SqlParameter[]
                        {
                            new SqlParameter("@id",xx.txtMemberID.Text)
                        };
                     DeleteOk = DAL.ExecuteQuery(sqlquery, pa);
                     if (DeleteOk == true)
                     {
                         MessageBox.Show("تم الحذف بنجاح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                         ClearrToolMember(xx);
                         CloseeToolMember(xx);
                         load_Data_Member(xx);
                     }

                     else
                     {
                         return;
                     }
                 }
                 else
                 {
                     CloseeToolMember(xx);
                     ClearrToolMember(xx);
                 }
             }
         }
         catch (Exception ex)
         {
             MessageBox.Show("لم يتم الحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
         }
     }



     //==========================================================

     public void CellDGV(PLL.frmMembers xx)
     {
         try
         {
             xx.txtMemberID.Text = xx.DGV.SelectedRows[0].Cells[0].Value.ToString();
             xx.txtMemberFullName.Text = xx.DGV.SelectedRows[0].Cells[1].Value.ToString();
             xx.txtMemberAddress.Text = xx.DGV.SelectedRows[0].Cells[2].Value.ToString();
             xx.txtMemberPhone.Text = xx.DGV.SelectedRows[0].Cells[3].Value.ToString();
             xx.dtpMemberReqistraionDate.Text = xx.DGV.SelectedRows[0].Cells[4].Value.ToString();
             xx.dtpMemberAge.Text = xx.DGV.SelectedRows[0].Cells[5].Value.ToString();
             IsUpdate = true;
             OpennMembers(xx);


         }
         catch (Exception ex)
         {
             // MessageBox.Show(ex.Message);
         }
     }


        #endregion


        #region viewMember
     //public void SearchMember(PLL.viewMember xx)
     //{
     //    try
     //    {
     //        DataTable dt = new DataTable();
     //        SqlDataAdapter da = new SqlDataAdapter();
     //        dt.Clear();
     //        switch (xx.cmbSearch.SelectedIndex)
     //        {
     //            case 0://MemberID
     //                da = new SqlDataAdapter("SELECT * FROM Members WHERE (MemberID = "+xx.txtSearch.Text+")", DAL.con);
     //                break;

     //            case 1://MemberName
     //                da = new SqlDataAdapter("SELECT * FROM Members WHERE (MemberName like N'% "+ xx.txtSearch.Text+"%')", DAL.con);
     //                break;

     //            case 2://MemberAddress
     //                da = new SqlDataAdapter("SELECT * FROM Members WHERE (MemberAddress = "+xx.txtSearch.Text+")", DAL.con);
     //                break;

     //            case 3://MemberPhone
     //                da = new SqlDataAdapter("SELECT * FROM Members WHERE (MemberPhone = "+xx.txtSearch.Text+")", DAL.con);
     //                break;

           
     //        }
     //        da.Fill(dt);
     //        xx.DGV.DataSource = dt;
     //    }
     //    catch (Exception ex)
     //    {
     //      MessageBox.Show(ex.Message);  
     //    }
         
     //}
     public void SearchMember(PLL.viewMember xx)
     {
         try
         {
             string value = xx.txtSearch.Text.Trim();

             DataTable dt = new DataTable();
             string query = "";

             SqlCommand cmd = new SqlCommand();
             cmd.Connection = DAL.con;

             switch (xx.cmbSearch.SelectedIndex)
             {
                 case 0: // MemberID
                     query = "SELECT * FROM Members WHERE MemberID = @value";
                     cmd.Parameters.AddWithValue("@value", value);
                     break;

                 case 1: // MemberName
                     query = "SELECT * FROM Members WHERE MemberName LIKE @value";
                     cmd.Parameters.AddWithValue("@value", "%" + value + "%");
                     break;

                 case 2: // MemberAddress
                     query = "SELECT * FROM Members WHERE MemberAddress LIKE @value";
                     cmd.Parameters.AddWithValue("@value", "%" + value + "%");
                     break;

                 case 3: // MemberPhone
                     query = "SELECT * FROM Members WHERE MemberPhone LIKE @value";
                     cmd.Parameters.AddWithValue("@value", "%" + value + "%");
                     break;
             }

             cmd.CommandText = query;

             SqlDataAdapter da = new SqlDataAdapter(cmd);
             da.Fill(dt);

             xx.DGV.DataSource = dt;
         }
         catch (Exception ex)
         {
             MessageBox.Show(ex.Message);
         }
     }
        #endregion

    }//close class
}//close namespace

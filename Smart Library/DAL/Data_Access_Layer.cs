using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace Smart_Library.DAL
{
    class Data_Access_Layer
    {
         public SqlConnection con;


        //كونستركتر بنفس اسم الكلاس لكي يتم تنفيذه تلقائيا عند فتح الكلاس وموجود داخله مسار الاتصال بقاعدة البيانات
        public Data_Access_Layer()
        {
            con = new SqlConnection(@"Data Source=REEM_PC\SQLEXPRESS;Initial Catalog=DB_Library;Integrated Security=True");
        }

        //داله تختبر الاتصال اذا مغلق تفتحة
        public void OpenCon()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        //==============================================

        //دالة تختبر الاتصال اذا مفتوح تغلقه

        public void CloseCon()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        //==============================================

        // تنفذ جملة استعلام اضافه عديل حذف
        public bool ExecuteQuery(string query, SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand();
            try
            {
                OpenCon();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;

                if (cmd.Parameters.Count > 0)
                    cmd.Parameters.Clear();

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
              //  MessageBox.Show(cmd.CommandText);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                cmd.Dispose();
               // OpenCon();
                CloseCon();
            }

        }


        //========================================

        //  هذي الداله تجيب له الاستعلام والبراميتر وهي ترجع لك ناتج الاستعلام وهي عباره عن جدول من نوع داتا تيبل
        public DataTable ExecuteReader(string query, SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand();
            DataTable dt = new DataTable();
            try
            {
                OpenCon();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
               
                dt.Load(cmd.ExecuteReader());
                return dt;
            }
            catch (Exception ex)
            {
                return new DataTable();
            }
            finally
            {
                cmd.Dispose();
                CloseCon();
            }
        }

        //========================================

        public DataTable ExecuteDataTable(string query, SqlParameter[] parameter)
        {
            SqlCommand cmd = new SqlCommand();
            DataTable dt = new DataTable();

            try
            {
                OpenCon();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;


                if (cmd.Parameters != null)
                    cmd.Parameters.AddRange(parameter);

                dt.Load(cmd.ExecuteReader());
                return dt;


            }
            catch (Exception ex)
            {
                return new DataTable();
            }
            finally
            {
                cmd.Dispose();
                CloseCon();
            }
        }
        //=============================================
        
        // هذي الداله ترجع لك قيمة رقمي
        public int GetIntValue(string query, SqlParameter[] parameters)
        {
            int resultNumber = 0;
            SqlCommand cmd = new SqlCommand();
            try
            {
                OpenCon();
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                resultNumber = (int)cmd.ExecuteScalar();
                return resultNumber;
            }
            catch (Exception ex)
            {
                return resultNumber;
            }
            finally
            {
                cmd.Dispose();
                CloseCon();
            }
        }
        //====================================================


        //هذي الداله تعطيها الاستعلام وهي ترد لك قيمة نصيه مثلا اسم الموظف
        public string resultString(string query, SqlParameter[] parameters)
        {
            string stringResult = "";
            SqlCommand cmd = new SqlCommand();
            try
            {
                cmd.Connection = con;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = query;
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                stringResult = cmd.ExecuteScalar().ToString();
                return stringResult;
            }
            catch (Exception ex)
            {
                return stringResult;
            }
            finally
            {
                cmd.Dispose();
                CloseCon();
            }

        }
        //===========================================
        
        //تعطيك اعلى قيمة  ايدي في الجدول
        public int maxno(string columnName, string tableName)
        {
            string query = "select max(" + columnName + ") from " + tableName + "";
            return GetIntValue(query, null);
        }

        //===============================================


       //تعبي لك المبوبوكس بيانات من قاعدة البيانات
        public void FillComboBox(ComboBox combo, string tableName, string displayColumn, string valueColumn, string whr)
        {
            string query = "";
            DataTable dt = new DataTable();
            query = "select " + displayColumn + " , " + valueColumn + " from " + tableName + " " + whr + "";
            //MessageBox.Show(query);
            dt = ExecuteReader(query, null);
            if (dt.Rows.Count > 0)
            {
                combo.DataSource = dt;
                combo.DisplayMember = displayColumn;
                combo.ValueMember = valueColumn;
                combo.AutoCompleteSource = AutoCompleteSource.ListItems;
                combo.AutoCompleteMode = AutoCompleteMode.Append;
            }
        }
        //========================================

        // هذي الداله تعبي الكمبوبوكس حق القائمة تعبيها بيانات من القاعدة
        public void FillToolStripComboBox(ToolStripComboBox combo, string tableName, string displayColumn, string valueColumn, string whr)
        {
            string query = "";
            DataTable dt = new DataTable();
            query = "select " + displayColumn + " , " + valueColumn + " from " + tableName + " " + whr + "";
            //MessageBox.Show(query);
            dt = ExecuteReader(query, null);
            if (dt.Rows.Count > 0)
            {
                combo.ComboBox.DataSource = dt;
                combo.ComboBox.DisplayMember = displayColumn;
                combo.ComboBox.ValueMember = valueColumn;
                combo.AutoCompleteSource = AutoCompleteSource.ListItems;
                combo.AutoCompleteMode = AutoCompleteMode.Append;
            }
        }
        //========================================

        //دالة تسجيل الدخول تتحقق من اسم المستخدم وكلمة المرور في قاعدة البيانات
        public bool loginuser(string User_Login, string password)
        {
            try
            {
                string query = "select UserNameLogin,UserPasswordLogin from [Users] where UserNameLogin = '" + User_Login + "' and UserPasswordLogin ='" + password + "'";
                DataTable dt = new DataTable();

                SqlParameter[] param =        
                {        
                    new SqlParameter("@UserNameLogin",User_Login),  
                    new SqlParameter("@UserPasswordLogin",password) 
 
             };
                dt = ExecuteReader(query, param);
                return dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        //========================================

        //هذي الداله تعمل لك لود للبيانات تاخذ اسم الجدول واسم التاتاجريت فيو
        public void LoadTable(string tblName, DataGridView dgv)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(); //هو من يعطي البيانات ويخزنها داخل الداتا تيبل 
            dt.Clear();
            da = new SqlDataAdapter("select * from " + tblName + "" , con);
            da.Fill(dt);
           // dgv.AutoGenerateColumns = false; // حتى لايتم انشاء اعمدة  تلقائية
            dgv.DataSource = dt;
        }
        //========================================


        //الداله تعطيها تاريخ الميلاد وتاريخ اليوم وتعطيك العمر
        public string GetPrintAge(DateTime dob, DateTime nowDate)
        {
            //try
            //{
                DateTime dateDOB = dob;
                DateTime dateNow = nowDate;


                double DayDOB = 0;
                double DayNow = 0;

                double MonthDOB = 0;
                double MonthNow = 0;

                double YearDOB = 0;
                double YearNow = 0;

                double DayDiff = 0;
                double MonthDiff = 0;
                double YearDiff = 0;

                //for take day
                DayDOB = dateDOB.Day;
                DayNow = dateNow.Day;

                //for take month
                MonthDOB = dateDOB.Month;
                MonthNow = dateNow.Month;

                //for take year
                YearDOB = dateDOB.Year;
                YearNow = dateNow.Year;

                //Calculate days
                DayDiff = DayNow - DayDOB;
                if (DayDiff < 0)
                {
                    DayDiff += 30;
                    MonthNow = MonthNow - 1;

                }

                //Calculate Month
                MonthDiff = DayNow - DayDOB;
                if (MonthDiff < 0)
                {
                    MonthDiff += 12;
                    YearNow = YearDOB - 1;

                }



                //calculate Year
                YearDiff = YearNow - YearDOB;

               return YearDiff + " سنه و" + MonthDiff + " شهر و " + DayDiff + "يوم  ";

            //}
            //catch (Exception ex)
            //{

            //}
        }
        

    }
}

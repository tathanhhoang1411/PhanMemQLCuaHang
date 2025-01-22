using PBL3_QuanLyQuanCafe.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Interop;

namespace PBL3_QuanLyQuanCafe
{
    public partial class fQROrder : Form
    {
        public string m_connect = @"Data Source =TATHANHHOANG\MSSQLSERVER06; Database = QLCF; Integrated Security = True";
        SqlConnection con = null;
        public delegate void NewHome();
        public event NewHome OnNewHome;
        public fQROrder()
        {
            InitializeComponent();
            try
            {
                try
                {
                    SqlClientPermission ss = new SqlClientPermission(System.Security.Permissions.PermissionState.Unrestricted);
                    ss.Demand();
                }
                catch (Exception)
                {

                    throw;
                }
                SqlDependency.Stop(m_connect);
                SqlDependency.Start(m_connect);
                con = new SqlConnection(m_connect);
            } 
            catch(Exception)
            {
            }

        }


        public void Form1_OnNewHome()
        {

            ISynchronizeInvoke i = (ISynchronizeInvoke)this;
            if (i.InvokeRequired)//tab
            {
                NewHome dd = new NewHome(Form1_OnNewHome);
                i.BeginInvoke(dd, null);
                
                return;
            }
            LoadData();
            fAlert frm = new fAlert();
            frm.showAlert("Loaded Change", fAlert.enmType.Success);
        }

        //Ham load data
        void LoadData()
        {
            //
            //dgvCustomer.Rows.Clear();
            DataTable table = CustomerBLL.Instance.GetListCustomer();

            //// Lọc các dòng có giá trị "is_deleted" là false
            //if (table.Columns.Contains("is_deleted"))
            //{
            //    table.Columns.Remove("is_deleted");
            //}
            //table.Columns.Add("GioiTinh", typeof(string));
            //if (table.Columns.Contains("sex"))
            //{
            //    foreach (DataRow row in table.Rows)
            //    {
            //        row["GioiTinh"] = row["sex"].ToString() == "1" ? "Nam" : "Nữ";
            //        /* row["sex"] = sexValue == 1 ? "Nam" : "Nữ";*/
            //    }
            //}
            //table.Columns.Remove("sex");

            //dgvCustomer.DataSource = table;
            //dgvCustomer.Columns["id"].HeaderText = "Mã khách hàng";
            //dgvCustomer.Columns["name"].HeaderText = "Tên khách hàng";
            //dgvCustomer.Columns["phonenumber"].HeaderText = "Số điện thoại";
            //dgvCustomer.Columns["GioiTinh"].HeaderText = "Giới tính";
            //dgvCustomer.Columns["address"].HeaderText = "Địa chỉ";
            //dgvCustomer.Columns["email"].HeaderText = "Email";
            //dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //
            DataTable dt = new DataTable();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }

            SqlCommand cmd = new SqlCommand("SELECT   masv, tensv  from dbo.tbl_sinhvien", con);
            cmd.Notification = null;

            SqlDependency de = new SqlDependency(cmd);
            de.OnChange += new OnChangeEventHandler(de_OnChange);

            dt.Load(cmd.ExecuteReader(CommandBehavior.CloseConnection));
            dataGridView1.DataSource = dt;
        }
        public void de_OnChange(object sender, SqlNotificationEventArgs e)
        {
            SqlDependency de = sender as SqlDependency;
            de.OnChange -= de_OnChange;
            if (OnNewHome != null)
            {
                OnNewHome();
            }
        }

        private void fQROrder_Load(object sender, EventArgs e)
        {
            OnNewHome += new NewHome(Form1_OnNewHome);//tab
            //load data vao datagrid
            LoadData();
        }
    }
}

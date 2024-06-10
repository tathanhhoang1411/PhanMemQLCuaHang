using PBL3_QuanLyQuanCafe.BLL;
using PBL3_QuanLyQuanCafe.DAL;
using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PBL3_QuanLyQuanCafe
{
    public partial class fKhachHang : Form
    {
        string title = "Hệ thống quản lý quán cafe";
        private int lastSyncVersion;
        public fKhachHang()
        {
            lastSyncVersion = int.Parse(ConfigurationManager.AppSettings["LastSyncVersion"]);
            InitializeComponent();
            LoadDatagrid();
            CheckForChanges();

            //comboBoxDanhMuc.SelectedIndex = 0;
        }
        private void SaveLastSyncVersion(int version)
        {
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings["LastSyncVersion"].Value = version.ToString();
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
        private void CheckForChanges()
        {
            DataTable changes = CustomerBLL.Instance.GetChangedCustomers(lastSyncVersion);

            foreach (DataRow row in changes.Rows)
            {
                string changeType = row["SYS_CHANGE_OPERATION"].ToString();
                string customerId = row["id"].ToString();

                if (changeType == "I")
                {
                    // Handle Insert
                }
                else if (changeType == "U")
                {
                    // Handle Update
                }
                else if (changeType == "D")
                {
                    // Handle Delete
                }
            }
            if (changes.Rows.Count > 0)
            {
                int highestVersion = changes.AsEnumerable().Max(row => Convert.ToInt32(row["SYS_CHANGE_VERSION"]));
                lastSyncVersion = highestVersion;
                SaveLastSyncVersion(highestVersion);
            }
        }

            public void LoadDatagrid()
        {
            dgvCustomer.Rows.Clear();
            DataTable table = CustomerBLL.Instance.GetListCustomer();
           
            // Lọc các dòng có giá trị "is_deleted" là false
            if (table.Columns.Contains("is_deleted"))
            {
                table.Columns.Remove("is_deleted");
            }
            table.Columns.Add("GioiTinh", typeof(string));
            if (table.Columns.Contains("sex"))
            {
                foreach (DataRow row in table.Rows)
                {
                    row["GioiTinh"]  = row["sex"].ToString() == "1" ? "Nam" : "Nữ";
                   /* row["sex"] = sexValue == 1 ? "Nam" : "Nữ";*/
                }
            }
            table.Columns.Remove("sex");

            dgvCustomer.DataSource = table;
            dgvCustomer.Columns["id"].HeaderText = "Mã khách hàng";
            dgvCustomer.Columns["name"].HeaderText = "Tên khách hàng";
            dgvCustomer.Columns["phonenumber"].HeaderText = "Số điện thoại";
            dgvCustomer.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvCustomer.Columns["address"].HeaderText = "Địa chỉ";
            dgvCustomer.Columns["email"].HeaderText = "Email";
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void iconButtonThemSP_Click(object sender, EventArgs e)
        {
            // Thêm khách hàng mới
        }

        private void iconButtonTimkiem_Click(object sender, EventArgs e)
        {
            //string name = textBoxName.Text.Trim();
            //string sex = comboBoxDanhMuc.Text.Trim();
            //if (name.Equals("Nhập tên khách hàng")) name = "";
            //if (sex.Equals("Tất cả")) sex = "";
            //dgvCustomer.Rows.Clear();
            //DataTable table = CustomerBLL.Instance.GetListCustomer(name, sex);
            //int i = 0;
            //foreach (DataRow row in table.Rows)
            //{
            //    i++;
            //    string id = row["customer_id"].ToString();
            //    string displayName = row["name"].ToString();
            //    string phone = row["phone"].ToString();
            //    string addr = row["address"].ToString();
            //    string gender = row["sex"].ToString();
            //    string email = row["email"].ToString();
            //    dgvCustomer.Rows.Add(i, id, displayName, phone, addr, gender, email);
            //}
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Xử lý sự kiện click vào nội dung trong DataGridView nếu cần
        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            if (textBoxName.Text != "Nhập tên khách hàng")
            {
                if (textBoxName.Text.Contains("Nhập tên khách hàng"))
                {
                    textBoxName.Text = textBoxName.Text.Replace("Nhập tên khách hàng", "");
                    textBoxName.SelectionStart = 1;
                }
            }
            if (textBoxName.Text == "")
            {
                textBoxName.Text = "Nhập tên khách hàng";
                textBoxName.ForeColor = Color.Gray;
                return;
            }
            textBoxName.ForeColor = Color.Black;
        }

        private void comboBoxDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void fKhachHang_Load(object sender, EventArgs e)
        {

        }
    }
}

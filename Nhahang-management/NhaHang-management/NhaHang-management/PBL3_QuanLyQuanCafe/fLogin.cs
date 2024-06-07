using PBL3_QuanLyQuanCafe.BLL;
using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Windows.Forms;

namespace PBL3_QuanLyQuanCafe
{
    public partial class fLogin : Form
    {
        private static bool iconbuttonshow_Bringtofront = true;

        public fLogin()
        {
            InitializeComponent();
            iconButtonHide.Hide();
            iconButtonShow.Hide();
            txtUsername.SelectionStart = 0;
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtUsername.Text != "Enter Username")
                {
                    if (txtUsername.Text.Contains("Enter Username"))
                    {
                        txtUsername.Text = txtUsername.Text.Replace("Enter Username", "");
                        txtUsername.SelectionStart = 1;
                    }
                }
                if (txtUsername.Text == "")
                {
                    txtUsername.Text = "Enter Username";
                    txtUsername.ForeColor = System.Drawing.Color.Gray;
                    return;
                }
                txtUsername.ForeColor = System.Drawing.Color.Black;
                label3.Visible = false;
            }
            catch { }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtPassword.Text != "Enter Password")
                {
                    if (iconbuttonshow_Bringtofront)
                    {
                        txtPassword.PasswordChar = '*';
                    }
                    else
                    {
                        txtPassword.PasswordChar = '\0';
                    }
                    iconButtonHide.Show();
                    iconButtonShow.Show();
                    if (txtPassword.Text.Contains("Enter Password"))
                    {
                        txtPassword.Text = txtPassword.Text.Replace("Enter Password", "");
                        txtPassword.SelectionStart = 1;
                    }
                }
                else
                {
                    txtPassword.PasswordChar = '\0';
                    iconButtonHide.Hide();
                    iconButtonShow.Hide();
                }
                if (txtPassword.Text == "")
                {
                    txtPassword.Text = "Enter Password";
                    return;
                }
            }
            catch { }
        }

        private void txtUsername_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Enter Username")
            {
                txtUsername.SelectionStart = 0;
            }
        }

        private void txtPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Enter Password")
            {
                txtPassword.SelectionStart = 0;
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "adminhoang";
            txtPassword.Text = "admin";
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (username == "Username")
            {
                label3.Visible = true;
                txtUsername.Focus();
                return;
            }
            if (password == "Password")
            {
                txtPassword.Focus();
                return;
            }

            if (Login(username, password))
            {
                txtUsername.Clear();
                txtPassword.Clear();
                Account loginAccount = AccountBLL.Instance.GetAccountByUsername(username);
                DateTime dateTime = DateTime.Now;
                //TimeKeepingBLL.Instance.InsertTimeKeeping(username,"0", dateTime, DateTime.Now.AddMinutes(10)) ;
                fMain formMain = new fMain(loginAccount);
                this.Hide();
                formMain.Show();
            }
           else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool Login(string username, string password)
        {
            return AccountBLL.Instance.Login(username, password);
        }

        private void iconButtonShow_Click(object sender, EventArgs e)
        {
            iconButtonHide.BringToFront();
            txtPassword.PasswordChar = '\0';
            iconbuttonshow_Bringtofront = false;
        }

        private void iconButtonHide_Click(object sender, EventArgs e)
        {
            iconButtonShow.BringToFront();
            txtPassword.PasswordChar = '*';
            iconbuttonshow_Bringtofront = true;
        }

        private void fLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn chắc chắn muốn thoát chương trình?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            {
                e.Cancel = true;
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

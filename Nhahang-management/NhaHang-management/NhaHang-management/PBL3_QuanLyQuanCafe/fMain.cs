using FontAwesome.Sharp;
using PBL3_QuanLyQuanCafe.BLL;
using PBL3_QuanLyQuanCafe.DAL;
using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PBL3_QuanLyQuanCafe
{
    public partial class fMain : Form
    {

       
        private DateTime dateLogin = new DateTime();
        private DateTime dateLogout = new DateTime();
        private Account accountLogin;

        public Account AccountLogin
        {
            get => accountLogin;
            set
            {
                accountLogin = value;
                //LockTabAdmin_PhanQuyen(accountLogin.Type);
            }
        }
        private IconButton currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;
        public fMain(Account acc)
        {
            this.AccountLogin = acc;
            InitializeComponent();
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            panelMenu.Controls.Add(leftBorderBtn);
            LockTabAdmin_PhanQuyen(accountLogin.Type);
            labelHello.Text = "Xin chào " + accountLogin.Displayname;
            lblTime.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblDay.Text = DateTime.Now.ToString("hh:mm:ss tt");
            dateLogin = DateTime.Now;
        }
        void LockTabAdmin_PhanQuyen(string type)
        {
            if (AccountLogin.Type != "Quản Lý") // nếu là nhân viên thì không thể thao tác các chức năng của quản lý có thể thao tác được
            {
                iconButtonNhanvien.Hide();
                iconButtonThongKe.Hide();
                iconBtnLuong.Hide();
            }
            //tàiKhoảnToolStripMenuItem.Text += " (" + accountLogin.Displayname + ")";
        }
        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
            public static Color color7 = Color.FromArgb(200, 110, 151);
            public static Color color8 = Color.FromArgb(50, 100, 201);
            public static Color color9 = Color.FromArgb(100, 50, 192);
            public static Color color10 = Color.FromArgb(200, 10, 100);
            public static Color color11 = Color.FromArgb(0, 10, 200);
            public static Color color12= Color.FromArgb(200, 100, 10);
        }
        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(37, 36, 81);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                //Left border button
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                // icon form con hien tai
                iconFormConHienTai.IconChar = currentBtn.IconChar;
                iconFormConHienTai.ForeColor = color;
                // lable tieu de
                labelTieuDe_FormCon.Text = currentBtn.Text;
                labelTieuDe_FormCon.ForeColor = color;
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.Black;
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }
        private void OpenChildForm(Form ChildForm)
        {
            if(currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;    
            panelDesktop.Controls.Add(ChildForm);
            panelDesktop.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show(); 

        }
        private void iconButtonBanhang_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new fBanHang(accountLogin));
        }

        private void iconButtonSanpham_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color2);
            OpenChildForm(new fSanPham());
        }

        private void iconButtonNhanvien_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color3);
            OpenChildForm(new fNhanVien());
        }

        private void iconButtonDanhMuc_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color6);
            OpenChildForm(new fDanhMuc());
        }


        private void iconButtonBan_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color5);
            OpenChildForm(new fBan());
        }
        private void iconButtonThongKe_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new ChartForm());

        }

        private void buttonHome_Click(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
                Reset();
            }
        }

        private void Reset()
        {
            DisableButton();
            leftBorderBtn.Visible = false;
            iconFormConHienTai.IconChar = IconChar.Home;
            iconFormConHienTai.ForeColor = Color.MediumPurple;
            labelTieuDe_FormCon.Text = "Home";
            labelTieuDe_FormCon.ForeColor = Color.MediumPurple;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
                Application.Exit();
        }


        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            fDoiMK MK = new fDoiMK(accountLogin);
            MK.ShowDialog();
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color6);
            OpenChildForm(new fTroGiup());
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color6);
            OpenChildForm(new BillForm());
        }

        private void iconButtonKhachHang_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color4);
            OpenChildForm(new fKhachHang());
        }

        private void iconBtnLuong_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color7);
            OpenChildForm(new SalaryForm());
        }

        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color8);
            OpenChildForm(new BillForm());
        }

        private void iconBtnScan_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color9);
            OpenChildForm(new fQRcodeScanner());
        }

        private void fMain_Load(object sender, EventArgs e)
        {

        }

        private void iconBtnLOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Thoát tài khoản?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                fLogin fLogin = new fLogin();
                fLogin.Show();
                this.Close();

            }
        }

        private void fontDialog1_Apply(object sender, EventArgs e)
        {

        }

        private void iconBtnNotifi_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color10);
            OpenChildForm(new fNotification());
        }
        //Nơi này lưu tất cả bill QR đã đặt 
        private void iconBtnQROrder_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color11);
            OpenChildForm(new fQROrder());
        }

        private void iconPay_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color12);
            OpenChildForm(new finfoPayQR());
        }
    }
}

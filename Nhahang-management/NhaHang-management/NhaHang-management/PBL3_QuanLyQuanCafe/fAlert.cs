using PBL3_QuanLyQuanCafe.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PBL3_QuanLyQuanCafe
{
    public partial class fAlert : Form
    {
        public enum enmAction
        {
            wait,
            start,
            close
        }

        public enum enmType
        {
            Success,
            Warning,
            Error,
            Info
        }
        private fAlert.enmAction action;

        public fAlert()
        {
            InitializeComponent();
        }

        private int x, y;

        private void fAlert_Load(object sender, EventArgs e)
        {
        }

        int dem = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (this.action)
            {
                case enmAction.wait:
                    timer1.Interval = 5000;
                    action = enmAction.close;
                    while (prbar.Value <= 100)
                    {
                        prbar.Value += 20;
                        Thread.Sleep(100);
                    }
                    break;
                case fAlert.enmAction.start:
                    this.timer1.Interval = 1;
                    this.Opacity += 0.1;
                    if (this.x < this.Location.X)
                    {
                        this.Left--;
                    }
                    else
                    {
                        if (this.Opacity == 1.0)
                        {
                            action = fAlert.enmAction.wait;
                        }
                    }

                    break;
                case enmAction.close:
                    timer1.Interval = 1;
                    this.Opacity -= 0.1;
                    this.Left -= 3;
                    if (base.Opacity == 0.0)
                    {
                        base.Close();
                    }
                    break;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            timer1.Interval = 1;
            action = enmAction.close;

        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }


        public void showAlert(string msg, enmType type)
        {
            prbar.BackColor = Color.Green;
            this.Opacity = 0.0;
            this.StartPosition = FormStartPosition.Manual;
            string fname;

            for (int i = 1; i < 10; i++)
            {
                fname = "alert" + i.ToString();
                fAlert frm = (fAlert)Application.OpenForms[fname];

                if (frm == null)
                {
                    this.Name = fname;
                    this.x = Screen.PrimaryScreen.WorkingArea.Width - this.Width + 15;
                    this.y = Screen.PrimaryScreen.WorkingArea.Height - this.Height * i - 5 * i;
                    this.Location = new Point(this.x, this.y);
                    break;

                }

            }
            this.x = Screen.PrimaryScreen.WorkingArea.Width - base.Width - 5;

            switch (type)
            {
                case enmType.Success:
                    pictureBox1.Image =Properties.Resources.success;
                    this.BackColor = Color.GreenYellow;
                    break;
                case enmType.Error:
                    pictureBox1.Image = Properties.Resources.warning;
                    this.BackColor = Color.DarkRed;
                    break;
                case enmType.Info:
                    pictureBox1.Image = Properties.Resources.info;
                    this.BackColor = Color.RoyalBlue;
                    break;
                case enmType.Warning:
                    pictureBox1.Image = Properties.Resources.error;
                    this.BackColor = Color.DarkOrange;
                    break;
            }

            this.lblMessage.Text = msg;
            this.Show();
            this.action = enmAction.start;
            this.timer1.Interval = 1;
            this.timer1.Start();
        }

    }
}

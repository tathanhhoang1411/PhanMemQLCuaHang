using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PBL3_QuanLyQuanCafe
{
    public partial class fNotification : Form
    {
        public fNotification()
        {
            InitializeComponent();
        }
        public void Alert(string msg, fAlert.enmType type)
        {
            fAlert frm = new fAlert();
            frm.showAlert(msg, type);
        }
        private void btnPress_Click(object sender, EventArgs e)
        {
            Alert("Success Alert", fAlert.enmType.Success);
            Alert("Info Alert", fAlert.enmType.Info);
            Alert("Warning Alert", fAlert.enmType.Warning);
            Alert("Error Alert", fAlert.enmType.Error);

        }
    }
}

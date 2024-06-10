using CrystalDecisions.Shared;
using Microsoft.AspNet.SignalR.Hosting;
using Microsoft.AspNet.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QRCoder.PayloadGenerator.ShadowSocksConfig;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using PBL3_QuanLyQuanCafe.DAL;
using RestSharp;
using Method = RestSharp.Method;
using ParameterType = RestSharp.ParameterType;

namespace PBL3_QuanLyQuanCafe
{
    public partial class finfoPayQR : Form
    {
        public finfoPayQR()
        {
            InitializeComponent();
        }

        private void finfoPayQR_Load(object sender, EventArgs e)
        {
            using (WebClient client = new WebClient())
            {
                var htmlData = client.DownloadData("https://api.vietqr.io/v2/banks");
                var bankRawJson = Encoding.UTF8.GetString(htmlData);
                var listBankData = JsonConvert.DeserializeObject<Bank>(bankRawJson);

                cb_nganhang.DataSource = listBankData.data;   // list banks
                cb_nganhang.DisplayMember = "custom_name";
                cb_nganhang.ValueMember = "bin";
                cb_nganhang.DisplayMember = listBankData.data.FirstOrDefault().bin;
                cb_template.SelectedIndex = 0;
            }
        }
        public Image Base64ToImage(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
            ms.Write(imageBytes, 0, imageBytes.Length);
            System.Drawing.Image image = System.Drawing.Image.FromStream(ms, true);
            return image;
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {
            double payQR = double.Parse(txtSoTien.Value.ToString());
            MakeQR(payQR);
        }
        public void MakeQR(double payQR)
        {
            try
            {
                //"accountNo": STK,
                //"accountName": "",
                //"acqId": 970415,
                //"amount": 79000,
                //"addInfo": "Ung Ho Quy Vac Xin",
                //"format": "text",
                //"template": "compact"
                var apiRequest = new ApiRequest();
                apiRequest.acqId = Convert.ToInt32(cb_nganhang.SelectedValue.ToString());
                apiRequest.accountNo = long.Parse(txtSTK.Text);
                apiRequest.accountName = txtTenTaiKhoan.Text;
                apiRequest.amount = Convert.ToInt32(payQR.ToString());
                apiRequest.format = "text";
                apiRequest.template = cb_template.Text;
                var jsonRequest = JsonConvert.SerializeObject(apiRequest);
                // use restsharp for request api.
                var client = new RestClient("https://api.vietqr.io/v2/generate");
                var request = new RestRequest();

                request.Method = Method.Post;
                request.AddHeader("Accept", "application/json");

                request.AddParameter("application/json", jsonRequest, ParameterType.RequestBody);

                var response = client.Execute(request);
                var content = response.Content;
                var dataResult = JsonConvert.DeserializeObject<ApiResponse>(content);


                try { var image = Base64ToImage(dataResult.data.qrDataURL.Replace("data:image/png;base64,", "")); pictureBox1.Image = image; }
                catch(Exception ex) { MessageBox.Show(ex.Message.ToString()); }
                
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }
    }
}

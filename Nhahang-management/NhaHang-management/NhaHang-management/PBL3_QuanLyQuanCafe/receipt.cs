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
using Microsoft.Reporting.WinForms;
using Newtonsoft.Json;
using PBL3_QuanLyQuanCafe.BLL;
using PBL3_QuanLyQuanCafe.DTO;
using QRCoder;

namespace PBL3_QuanLyQuanCafe
{
    public partial class receipt : Form
    {
        fBanHang bh;
        private Account accountLogin;
        settlePayment payment;
        public Account AccountLogin
        {
            get => accountLogin;
            set
            {
                accountLogin = value;
                //LockTabAdmin_PhanQuyen(accountLogin.Type);
            }
        }
        public receipt(fBanHang fbh, Account acc,double change,double cash,double sale)
        {
            InitializeComponent();
            bh = fbh;
            this.AccountLogin = acc;
            loadMoney(cash.ToString(), change.ToString(), sale.ToString());
        }

        private void receipt_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
        }
        private struct modelBillPrinter
        {
            public string idBill;
            public string idTable;
            public string displayStaff;
            public string cashTotal;
            public string cashChange;
            public string cash;
            public ReportDataSource reportDataSource;

        }
        public void loadMoney(string pcash, string pchange,string psale)
        {
            ReportDataSource rptDataSource;
            try
            {
                int discount = (int)bh.nmDiscount.Value;
                double totalPrice = double.Parse(psale);
                double finalTotalPrice = totalPrice - (totalPrice / 100) * discount;

                this.reportViewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reports\rptReceipt.rdlc";
                this.reportViewer1.LocalReport.DataSources.Clear();

                DataSet1 ds = new DataSet1();
                var sqlconnectstring = @"Data Source = TATHANHHOANG\MSSQLSERVER04; Database = QLCF; Integrated Security = True";
                var connection = new SqlConnection(sqlconnectstring);
                connection.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                Table table = bh.listViewHoadon.Tag as Table;
                string idbill = BillBLL.Instance.LayIDBillMoiThanhToanTheoIDTable(table.Id);
                da.SelectCommand = new SqlCommand("select f.name as tensp, bi.count as soluong,b.datecheckout as time, f.price as dongia ,f.price * bi.count as thanhtien from Bill as b, BillInfo as bi, Food as f where b.id = bi.idBill and bi.idFood = f.id  and b.idTable = '" + table.Id+ "'"+ "and b.id='"+ idbill + "'", connection);
                da.Fill(ds.Tables["dtReceipt"]);
                connection.Close();

                ReportParameter pidBill = new ReportParameter("pidBill",idbill);
                ReportParameter pMaBan = new ReportParameter("pMaBan",table.Id);
                ReportParameter pTenNV = new ReportParameter("pTenNV",accountLogin.Displayname);
                ReportParameter pTotal= new ReportParameter("pTotal", finalTotalPrice.ToString());
                ReportParameter pCash = new ReportParameter("pCash",pcash);
                ReportParameter pChanel= new ReportParameter("pChanel",pchange);


                //add to the local reportView
                reportViewer1.LocalReport.SetParameters(pidBill);
                reportViewer1.LocalReport.SetParameters(pMaBan);
                reportViewer1.LocalReport.SetParameters(pTenNV);
                reportViewer1.LocalReport.SetParameters(pTotal);
                reportViewer1.LocalReport.SetParameters(pChanel);
                reportViewer1.LocalReport.SetParameters(pCash);

                rptDataSource = new ReportDataSource("DataSet1", ds.Tables["dtReceipt"]);
                reportViewer1.LocalReport.DataSources.Add(rptDataSource);
                reportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.FullPage;
                reportViewer1.ZoomPercent = 30;
                modelBillPrinter modelPrinter = new modelBillPrinter()
                {
                    //reportDataSource = rptDataSource,
                    idBill = idbill,
                    idTable = table.Id,
                    //displayStaff=accountLogin.Displayname,
                    cashTotal=finalTotalPrice.ToString(),
                    //cashChange= pchange,
                    //cash=pcash
                 };
                ptrContainerQR.Image = CreateQRCode(modelPrinter);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warring!");
            }
        }
        private Bitmap CreateQRCode(object data)
        {
            // Chuyển đối tượng thành chuỗi JSON thành string
            string jsonString = JsonConvert.SerializeObject(data);

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(jsonString, QRCodeGenerator.ECCLevel.H);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    int desiredWidth = 200; // Thay đổi kích thước này theo yêu cầu
                    int desiredHeight = 200;
                    Bitmap qrCodeImage = qrCode.GetGraphic(2,desiredWidth.ToString(), desiredHeight.ToString());
                    return qrCodeImage;
                }
            }

        }
    }
}

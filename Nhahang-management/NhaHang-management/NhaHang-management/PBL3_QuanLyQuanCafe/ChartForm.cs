using PBL3_QuanLyQuanCafe.BLL;
using PBL3_QuanLyQuanCafe.DAL;
using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace PBL3_QuanLyQuanCafe
{
    public partial class ChartForm : Form
    {
        List<string> months = new List<string>();
        List<float> values = new List<float>();
        DataTable numberFoodSource = new DataTable();
        public ChartForm()
        {
            InitializeComponent();
            LoadCbbRevenueYear();
            cbbRevenueYear.SelectedItem = "2022";
            LoadDataTabPage1("2022");
            LoadDataTabPage2();
        }
        private void LoadDataTabPage1(string year)
        {
            LoadToalRevenue(year);
            LoadRevenueChart();
        }
       

        private void LoadToalRevenue(string year)
        {
            drvTotalRevenue.DataSource = null;
            drvTotalRevenue.DataSource = BillDAL.Instance.GetTotalRevenue(year);
            DataTable dt = (DataTable)drvTotalRevenue.DataSource;
            months.Clear();
            values.Clear();
            foreach (DataRow dr in dt.Rows)
            {
                months.Add(dr["Thang"].ToString());
                float tongDoanhThu = float.Parse(dr["TongDoanhThu"].ToString());
                values.Add(tongDoanhThu);
               
            }
        }
        private double TotalPrice(string year)
        {
            drvTotalRevenue.DataSource = null;
            drvTotalRevenue.DataSource = BillDAL.Instance.GetTotalRevenue(year);
            DataTable dt = (DataTable)drvTotalRevenue.DataSource;
            months.Clear();
            values.Clear();
            double totalRevenue = 0;
            foreach (DataRow dr in dt.Rows)
            {
                months.Add(dr["Thang"].ToString());
                float tongDoanhThu = float.Parse(dr["TongDoanhThu"].ToString());
                values.Add(tongDoanhThu);
                totalRevenue += Math.Round(tongDoanhThu);
            }
            return totalRevenue;
        }
        private void LoadCbbRevenueYear()
        {
            cbbRevenueYear.DataSource = TimeKeepingBLL.Instance.GetListYear();
        }
        private void LoadRevenueChart()
        {
            int index = 0;
            chartRevenue.Series["Tổng thu"].Points.Clear();
            for (int i = 1; i <= 12; i++)
            {
                String month = i.ToString();
                if (months.Contains(i.ToString()))
                {
                    chartRevenue.Series["Tổng thu"].Points.AddXY(month, values[index]);
                    index++;
                }
                else
                {
                    chartRevenue.Series["Tổng thu"].Points.AddXY(month, 0);
                }
            }
        }

        private void cbbRevenueYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            string year = (string)cbbRevenueYear.SelectedValue;
            LoadDataTabPage1(year);
        }
        private void LoadDataTabPage2()
        {
            LoadCbbCategory();
            LoadTableFood();
            LoadFoodChart();
        }
        private void LoadCbbCategory()
        {
            List<FoodCategory> categorys = FoodCategoryDAL.Instance.GetListCategory();
            categorys.Insert(0, new FoodCategory("", "Tất cả"));
            cbbCategory.DataSource = categorys;
            cbbCategory.DisplayMember = "name";
            cbbCategory.SelectedIndex = 0;
        }
        private void LoadTableFood()
        {
            string idCategory = (cbbCategory.SelectedItem as FoodCategory).Id;
            drvFood.DataSource = BillInfoDAL.Instance.GetNumberFood(idCategory);
            numberFoodSource.Clear();
            numberFoodSource = BillInfoDAL.Instance.GetNumberFood(idCategory);
        }
        private void LoadFoodChart()
        {
            chartFood.Series[0].Points.Clear();
            if (numberFoodSource != null)
            {
                foreach (DataRow dr in numberFoodSource.Rows)
                {
                    string name = dr["TenMonAn"].ToString();
                    string number = dr["SoLanGoi"].ToString();
                    chartFood.Series[0].Points.AddXY(name, number);
                }
            }

        }

        private void cbbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTableFood();
            LoadFoodChart();
        }
       
        private void iconButtonIn_Click(object sender, EventArgs e)
        {
            string idCategory = (cbbCategory.SelectedItem as FoodCategory).Id;
            var dataReport = BillInfoDAL.Instance.GetNumberFood(idCategory);

            ReportDoUong reportDoUong = new ReportDoUong();
            string a = cbbCategory.Text;
            // Tìm đối tượng văn bản trong báo cáo
            TextObject textObject = (TextObject)reportDoUong.ReportDefinition.ReportObjects["LoaiDoUong"];

            // Kiểm tra xem đối tượng văn bản có tồn tại không
            if (textObject != null)
            {
                // Thiết lập giá trị cho đối tượng văn bản
                textObject.Text = cbbCategory.Text;
            }

            reportDoUong.SetDataSource(dataReport);
            FormReportDoUong formReportDoUong = new FormReportDoUong();
            formReportDoUong.rptDoUong.ReportSource = reportDoUong;
            formReportDoUong.ShowDialog();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
                var dataDoanhThu = BillDAL.Instance.GetTotalRevenue(cbbRevenueYear.Text);
                ReportDoanhThu reportDoanhThu = new ReportDoanhThu();
                TextObject textObject = (TextObject)reportDoanhThu.ReportDefinition.ReportObjects["NamDoanhThu"];

                // Kiểm tra xem đối tượng văn bản có tồn tại không
                if (textObject != null)
                {
                    // Thiết lập giá trị cho đối tượng văn bản
                    textObject.Text = cbbRevenueYear.Text;
                }
                TextObject textObject2 = (TextObject)reportDoanhThu.ReportDefinition.ReportObjects["Total"];

                // Kiểm tra xem đối tượng văn bản có tồn tại không
                if (textObject2 != null)
                {
                // Thiết lập giá trị cho đối tượng văn bản
                textObject2.Text = TotalPrice(cbbRevenueYear.Text).ToString("#,0");
                }
                 reportDoanhThu.SetDataSource(dataDoanhThu);
                FormReportDoanhThu formReportDoanhThu = new FormReportDoanhThu();
                formReportDoanhThu.rptDoanhThu.ReportSource = reportDoanhThu;
                formReportDoanhThu.ShowDialog();
            
        }

        private void ChartForm_Load(object sender, EventArgs e)
        {

        }
    }
}

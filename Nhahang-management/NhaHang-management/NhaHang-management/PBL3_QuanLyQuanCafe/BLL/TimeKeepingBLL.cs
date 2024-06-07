using PBL3_QuanLyQuanCafe.DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace PBL3_QuanLyQuanCafe.BLL
{
    public class TimeKeepingBLL
    {
        private static TimeKeepingBLL instance;

        public static TimeKeepingBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new TimeKeepingBLL();
                return instance;
            }
            private set => instance = value;
        }

        private TimeKeepingBLL() { }

        public void InsertTimeKeeping(string userName, string salary, DateTime dateLogin, DateTime dateLogout)
        {
            string query = "INSERT INTO TimeKeeping (userName, dateLogin, dateLogout, salary) VALUES (@userName, @dateLogin, @dateLogout, @salary)";
            object[] parameters = { userName, dateLogin, dateLogout, salary };
            try
            {
                DataProvider.Instance.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting timekeeping record: " + ex.Message);
            }
        }

        public List<string> GetListYear()
        {
            List<string> years = new List<string>();
            string query = "SELECT DISTINCT YEAR(DateCheckIn) FROM Bill";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow dr in dt.Rows)
            {
                years.Add(dr[0].ToString());
            }
            return years;
        }

        public DataTable GetTotalSalary(string month, string year)
        {
            string query = $"SELECT Account.UserName, Account.DisplayName AS 'Tên nhân viên', SUM(dentaT) AS 'Phút', SUM(totalSalary) AS 'Lương' FROM Account, TimeKeeping WHERE Account.UserName = TimeKeeping.userName AND Account.userName != 'Quản Lý' AND MONTH(dateLogout) = @month AND YEAR(dateLogout) = @year GROUP BY Account.UserName, Account.DisplayName";
            object[] parameters = { month, year };
            return DataProvider.Instance.ExecuteQuery(query, parameters);
        }

        public DataTable GetTimeKeepingByUserName(string userName, string month, string year)
        {
            string query = $"SELECT TimeKeeping.id, dateLogin AS 'Giờ đăng nhập', dateLogout AS 'Giờ đăng xuất', dentaT AS 'Số phút', TimeKeeping.salary AS 'Lương theo giờ', totalSalary AS 'Lương của lượt đăng nhập' FROM TimeKeeping WHERE TimeKeeping.userName = @userName AND MONTH(dateLogout) = @month AND YEAR(dateLogout) = @year";
            object[] parameters = { userName, month, year };
            return DataProvider.Instance.ExecuteQuery(query, parameters);
        }
    }
}

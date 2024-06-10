using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PBL3_QuanLyQuanCafe.DAL
{
    public class CustomerDAL
    {
        private static CustomerDAL instance;

        public static CustomerDAL Instance
        {
            get
            {
                if (instance == null)
                    instance = new CustomerDAL();
                return instance;
            }
            private set => instance = value;
        }

        private CustomerDAL() { }

        public DataTable GetListCustomer()
        {
            string sql = "SELECT * FROM dbo.Customers";
            DataTable table = DataProvider.Instance.ExcuteQuery(sql);
            return table;
        }
        public DataTable GetChangedCustomers(int lastSyncVersion)
        {
            string query = @"
                DECLARE @lastSyncVersion bigint = 0;
                SELECT CT.SYS_CHANGE_VERSION, CT.SYS_CHANGE_OPERATION, C.*
                FROM CHANGETABLE(CHANGES dbo.Customers, @lastSyncVersion) AS CT
                INNER JOIN dbo.Customers AS C
                ON C.id = CT.id";
            using (SqlConnection connection = new SqlConnection(DataProvider.strconnection))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
        public DataTable GetListCustomerActive()
        {
            string sql = "SELECT * FROM dbo.Customers where is_deleted = 0";
            DataTable table = DataProvider.Instance.ExcuteQuery(sql);
            return table;
        }
        public DataTable SearchCustomer(string name)
        {
            string sql = "SELECT * FROM dbo.Customers WHERE CONCAT(Name, PhoneNumber, Address) LIKE N'%" + name + "%'";
            DataTable table = DataProvider.Instance.ExcuteQuery(sql);
            return table;
        }

        public bool InsertCustomer(string name, string phone, string address, string sex, string email)
        {
            string query = string.Format("INSERT INTO dbo.Customers (Name, PhoneNumber, Address, Sex, Email) VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}')", name, phone, address, sex, email);
            int result = DataProvider.Instance.ExcuteNonQuery(query);
            return result > 0;
        }

        public bool UpdateCustomer(string id, string name, string phone, string address, string sex, string email)
        {
            string query = string.Format("UPDATE dbo.Customers SET Name = N'{0}', PhoneNumber = N'{1}', Address = N'{2}', Sex = N'{3}', Email = N'{4}' WHERE CustomerID = '{5}'", name, phone, address, sex, email, id);
            int result = DataProvider.Instance.ExcuteNonQuery(query);
            return result > 0;
        }

        public bool DeleteCustomer(string id)
        {
            string query = string.Format("DELETE FROM dbo.Customers WHERE CustomerID = '{0}'", id);
            int result = DataProvider.Instance.ExcuteNonQuery(query);
            return result > 0;
        }
    }
}

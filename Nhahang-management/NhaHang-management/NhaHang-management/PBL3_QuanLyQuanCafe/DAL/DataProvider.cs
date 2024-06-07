using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PBL3_QuanLyQuanCafe.DAL
{
    public class DataProvider
    {
        private static DataProvider instance;

        public static DataProvider Instance 
        {
            get
            {
                if(instance == null) instance = new DataProvider();
                return instance;
            } 
            private set => instance = value; 
        }
        private DataProvider() { }
        private string strconnection = @"Data Source =TATHANHHOANG\MSSQLSERVER04; Database = QLCF; Integrated Security = True";
        public DataTable ExcuteQuery(string query, object[] parameter = null)
        {
            SqlConnection con = new SqlConnection(strconnection);
            SqlCommand sqlcom = new SqlCommand();
            sqlcom.CommandType = CommandType.Text;
            sqlcom.CommandText = query;
            sqlcom.Connection = con;
            if (parameter != null)
            {
                string[] listPara = query.Split(' ');
                int i = 0;
                foreach (string item in listPara)
                {
                    if (item.Contains('@'))
                    {
                        sqlcom.Parameters.AddWithValue(item, parameter[i]);
                        i++;
                    }
                }
            }
            SqlDataAdapter adapter = new SqlDataAdapter(sqlcom);
            DataTable table = new DataTable();
            adapter.Fill(table);
            //SqlDependency.Start(strconnection);
            //SqlDependency dependency = new SqlDependency(sqlcom);
            //dependency.OnChange += Dependency_OnChange;
            return table;
        }
        private void Dependency_OnChange(object sender, SqlNotificationEventArgs e)
        {
            //// Cập nhật dữ liệu trong Winform ứng dụng
            //fAlert fAlert = new fAlert();
            //fAlert.showAlert("Success", fAlert.enmType.Success);
        }
        public DataTable ExecuteQuery(string query, object[] parameter = null)
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(strconnection))
            {
                conn.Open();
                SqlCommand command = new SqlCommand(query, conn);

                if (parameter != null)
                {
                    string[] element = query.Split(' ');
                    int i = 0;
                    foreach (string item in element)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(table);
                conn.Close();
            }

            return table;
        }

        public int ExecuteNonQuery(string query, object[] parameters = null)
        {
            int affectedRows = 0;

            using (SqlConnection connection = new SqlConnection(strconnection))
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.CommandText = query;

                if (parameters != null)
                {
                    // Add parameters to the command if provided
                    for (int i = 0; i < parameters.Length; i++)
                    {
                        command.Parameters.AddWithValue($"@param{i}", parameters[i]);
                    }
                }

                try
                {
                    affectedRows = command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Handle SQL exception
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                finally
                {
                    connection.Close();
                }
            }

            return affectedRows;
        }
        public int ExcuteNonQuery2(SqlCommand command)
        {
            int rowsAffected = 0;

            using (SqlConnection connection = new SqlConnection(strconnection))
            {
                command.Connection = connection;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    // Handle exception
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
            }

            return rowsAffected;
        }
        public int ExcuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            SqlConnection con = new SqlConnection(strconnection);
            con.Open();
            SqlCommand sqlcom = new SqlCommand();
            sqlcom.CommandType = CommandType.Text;
            sqlcom.CommandText = query;
            sqlcom.Connection = con;
            if (parameter != null)
            {
                string[] listPara = query.Split(' ');
                int i = 0;

                foreach (string item in listPara)
                {
                    if (item.Contains('@'))
                    {
                        sqlcom.Parameters.AddWithValue(item, parameter[i]);
                        i++;
                    }
                }
            }
            SqlDataAdapter adapter = new SqlDataAdapter(sqlcom);
            data = sqlcom.ExecuteNonQuery();
            con.Close();
            return data;
        }
        public int ExcuteScalar(string query, object[] parameter = null)
        {
            object data = 0;
            SqlConnection con = new SqlConnection(strconnection);
            con.Open();
            SqlCommand sqlcom = new SqlCommand();
            sqlcom.CommandType = CommandType.Text;
            sqlcom.CommandText = query;
            sqlcom.Connection = con;
            if (parameter != null)
            {
                string[] listPara = query.Split(' ');
                int i = 0;
                foreach (string item in listPara)
                {
                    if (item.Contains('@'))
                    {
                        sqlcom.Parameters.AddWithValue(item, parameter[i]);
                        i++;
                    }
                }
            }
            SqlDataAdapter adapter = new SqlDataAdapter(sqlcom);
            data = sqlcom.ExecuteScalar();
            con.Close();
            return (int)data;
        }
    }
}

using PBL3_QuanLyQuanCafe.DAL;
using PBL3_QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PBL3_QuanLyQuanCafe.BLL
{
    public class CustomerBLL
    {
        private static CustomerBLL instance;

        public static CustomerBLL Instance
        {
            get
            {
                if (instance == null) instance = new CustomerBLL();
                return instance;
            }
            private set => instance = value;
        }

        private CustomerBLL() { }
        public DataTable GetChangedCustomers(int lastSyncVersion)
        {
            return CustomerDAL.Instance.GetChangedCustomers(lastSyncVersion);
        }

        /* public DataTable GetCustomerBySearch(string temp)
         {
             return CustomerDAL.Instance.GetCustomerBySearch(temp);
         }*/

        public DataTable GetListCustomer()
        {
            return CustomerDAL.Instance.GetListCustomer();
        }
        public DataTable GetListCustomerActive()
        {
            return CustomerDAL.Instance.GetListCustomerActive();
        }

        /* public DataTable TimkiemKhachHang(string ten, string sex)
         {
             return CustomerDAL.Instance.TimkiemKhachHang(ten, sex);
         }*/
    }
}

using PointOfSale.DataLinQ;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Business
{
    public static class CustomerBusiness
    {
        public static List<CustomerEntities> ReturnCustomer()
        {
            return CustomerDataLinQ.ReturnCustomer();

        }
        public static CustomerEntities ReturnCustomerNameById(int id)
        {
            return CustomerDataLinQ.ReturnCustomerNameById(id);
        }
        public static List<CustomerEntities> ReturnCustomerPaged(int page, int pageSize, out int totalRecords)
        {
            return CustomerDataLinQ.ReturnCustomerPaged(page, pageSize, out totalRecords);
        }
    }

}

using PointOfSale.Data;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.DataLinQ
{

    public static class CustomerDataLinQ
    {

        public static List<CustomerEntities> ReturnCustomer()
        {
            try
            {
                List<CustomerEntities> customers = new List<CustomerEntities>();
                List<Customer> customerLinq = new List<Customer>();
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                   var result = from c in contexto.Customer select c;
                    customerLinq = result.ToList();
                }
                foreach (var cust in customerLinq)
                {
                    customers.Add(new CustomerEntities(cust.Id, cust.IdentificationNumber, cust.FirstName, cust.LastName, cust.Address, cust.EmailAddress, cust.PhoneNumber, cust.City));
                }
                return customers;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in CustomerDataLinQ: " + ex.Message);
            }
        }
        public static CustomerEntities ReturnCustomerNameById(int id)
        {
            try
            {
                CustomerEntities customer = new CustomerEntities();

                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    Customer customerLinq = contexto.Customer.FirstOrDefault(c => c.Id == id);
                    customer.Id = customerLinq.Id;
                    customer.FirstName = customerLinq.FirstName;
                    customer.LastName = customerLinq.LastName;
                    customer.Address = customerLinq.Address;
                    customer.IdentificationNumber = customerLinq.IdentificationNumber;
                    customer.EmailAddress = customerLinq.EmailAddress;
                    customer.PhoneNumber = customerLinq.PhoneNumber;
                    customer.City = customerLinq.City;
                    return customer;
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ReturnCustomerNameById: " + ex.Message);
            }
        }
        public static List<CustomerEntities> ReturnCustomerPaged(int page, int pageSize, out int totalRecords)
        {
            try
            {
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    // Total de registros
                    totalRecords = contexto.Customer.Count();

                    // Paginación
                    var result = contexto.Customer
                        .OrderBy(c => c.Id)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    // Convertir a entidades
                    return result.Select(c => new CustomerEntities
                    (
                        c.Id,
                        c.IdentificationNumber,
                        c.FirstName,
                        c.LastName,
                        c.Address,
                        c.EmailAddress,
                        c.PhoneNumber,
                        c.City
                    )).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ReturnCustomerPaged: " + ex.Message);
            }
        }

    }
}

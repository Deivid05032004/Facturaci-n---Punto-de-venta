using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class CustomerEntities
    {
        public int Id { get; set; }
        public string IdentificationNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string City { get; set; }
        public CustomerEntities(int id, string identificationNumber, string firstName, 
            string lastName, string address, string emailAddress, string phoneNumber, string city)
        {
            Id = id;
            IdentificationNumber = identificationNumber;
            FirstName = firstName;
            LastName = lastName;
            Address = address;
            EmailAddress = emailAddress;
            PhoneNumber = phoneNumber;
            City = city;
        }
        public CustomerEntities()
        {
            
        }
    }
}

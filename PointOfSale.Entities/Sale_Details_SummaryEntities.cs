using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class Sale_Details_SummaryEntities
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Presentation { get; set; }
        public int Quantity { get; set; }
        public double SalePrice { get; set; }
        public double Subtotal { get; set; }

        public Sale_Details_SummaryEntities(int id, string productName, string brand, string presentation, int quantity, double salePrice, double subtotal)
        {
            Id = id;
            ProductName = productName;
            Brand = brand;
            Presentation = presentation;
            Quantity = quantity;
            SalePrice = salePrice;
            Subtotal = subtotal;
        }
        public Sale_Details_SummaryEntities()
        {
            
        }


    }
}

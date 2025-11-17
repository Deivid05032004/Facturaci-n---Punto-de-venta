using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class Sale_DetailEntities
    {
        public int Id { get; set; }
        public int HeadBoard_SaleId { get; set; }
        public ProductEntities Product { get; set; }
        public int Quantity { get; set; }
        public double SalePrice { get; set; }
        public double Subtotal { get; set; }


        public Sale_DetailEntities()
        {
            
        }

        public Sale_DetailEntities(int id, int headBoard_SaleId, ProductEntities product, int quantity, double salePrice, double subtotal)
        {
            Id = id;
            HeadBoard_SaleId = headBoard_SaleId;
            Product = product;
            Quantity = quantity;
            SalePrice = salePrice;
            Subtotal = subtotal;
        }
    }
}

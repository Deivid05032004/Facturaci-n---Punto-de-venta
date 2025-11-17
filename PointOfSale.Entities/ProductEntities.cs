using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class ProductEntities
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Brand { get; set; }
        public string Presentation { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public ProductEntities(int id, string name, string brand, string presentation, double price, int stock)
        {
            Id = id;
            Name = name;
            Brand = brand;
            Presentation = presentation;
            Price = price;
            Stock = stock;
        }
        public ProductEntities()
        {
            
        }
    }
}

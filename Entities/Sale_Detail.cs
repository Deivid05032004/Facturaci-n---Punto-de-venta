using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities;

public class Sale_Detail
{
    public int Id { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public double SalePrice { get; set; }
    public double Subtotal { get; set; }
    public Sale_Detail(int id, Product product, int quantity, double salePrice, double subtotal)
    {
        Id = id;
        Product = product;
        Quantity = quantity;
        SalePrice = salePrice;
        Subtotal = subtotal;
    }

   


}

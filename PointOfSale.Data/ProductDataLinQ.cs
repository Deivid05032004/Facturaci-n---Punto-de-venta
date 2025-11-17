using PointOfSale.Data;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.DataLinQ
{
    public static class ProductDataLinQ
    {
        public static List<ProductEntities> ReturnProduct()
        {
            try
            {
                List<ProductEntities> products = new List<ProductEntities>();
                List<Product> productLinq = new List<Product>();
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    var result = from p in contexto.Product select p;
                    productLinq = result.ToList();
                }
                foreach (var prod in productLinq)
                {
                    products.Add(new ProductEntities(prod.Id,prod.Name,prod.Brand,prod.Presentation,(double)prod.Price,prod.Stock));
                   
                }
                return products;
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ProductDataLinQ: " + ex.Message);
            }
        }
        public static ProductEntities ReturnProductById(int id)
        {
            try
            {
                ProductEntities product = new ProductEntities();
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    Product productLinq = contexto.Product.FirstOrDefault(p => p.Id == id);
                    product.Id = productLinq.Id;
                    product.Name = productLinq.Name;
                    product.Brand = productLinq.Brand;
                    product.Presentation = productLinq.Presentation;
                    product.Price = (double)productLinq.Price;
                    product.Stock = productLinq.Stock;
                    return product;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ReturnProductById: " + ex.Message);
            }
        }
        public static void UpdateStock(int product_Id, int quantitySold) 
        {
            try
            {
                using (DataClasses1DataContext context = new DataClasses1DataContext())
                {
                    var productToUpdate = context.Product.FirstOrDefault(p => p.Id == product_Id);
                    if (productToUpdate != null)
                    {
                        productToUpdate.Stock -= quantitySold;
                        context.SubmitChanges();
                    }
                    else 
                    {
                       throw new Exception("Product not found with Id: " + productToUpdate.Name);
                    }
                }
            }catch (Exception ex) 
            {
                throw new Exception("Error in UpdateStock: " + ex.Message);
            }
        }
        public static List<ProductEntities> ReturnProductPaged(int page, int pageSize, out int totalRecords)
        {
            try
            {
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    // Total de registros
                    totalRecords = contexto.Product.Count();

                    // Obtener page-size productos
                    var result = contexto.Product
                        .OrderBy(p => p.Id)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

                    return result.Select(p => new ProductEntities
                    (
                        p.Id,
                        p.Name,
                        p.Brand,
                        p.Presentation,
                        (double)p.Price,
                        p.Stock
                    )).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ReturnProductPaged: " + ex.Message);
            }
        }

    }
}

using PointOfSale.DataLinQ;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Business
{
    public static class ProductBusiness
    {
        public static List<ProductEntities> ReturnProduct()
        {
            return ProductDataLinQ.ReturnProduct();
        }
        public static ProductEntities ReturnProductById(int id)
        {
            return ProductDataLinQ.ReturnProductById(id);
        }
        public static List<ProductEntities> ReturnProductPaged(int page, int pageSize, out int totalRecords)
        {
            return ProductDataLinQ.ReturnProductPaged(page, pageSize, out totalRecords);
        }
    }
}

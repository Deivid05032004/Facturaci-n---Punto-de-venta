using PointOfSale.DataLinQ;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Business
{
    public static class HeadBoard_SaleBusiness
    {
        public static HeadBoard_SaleEntities NewSale(HeadBoard_SaleEntities sale)
        {
            return HeadBoard_SaleDataLinq.NewSale(sale);
        }
        public static int GetNextInvoiceNumber()
        {
            return HeadBoard_SaleDataLinq.GetNextInvoiceNumber();
        }
    }
}

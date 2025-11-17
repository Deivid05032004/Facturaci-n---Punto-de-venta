using PointOfSale.Data;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.DataLinQ
{
    public static class Sale_DetailDataLinq
    {
        public static Sale_DetailEntities NewSaleDetail(Sale_DetailEntities saleDetail)
        {
            try
            {
                Sale_Detail saleDetailLinq = new Sale_Detail();
                saleDetailLinq.Id = saleDetail.Id;
                saleDetailLinq.ProductId = saleDetail.Product.Id;
                saleDetailLinq.Quantity = saleDetail.Quantity;
                saleDetailLinq.SalePrice = (decimal)saleDetail.SalePrice;
                saleDetailLinq.Subtotal = (decimal)saleDetail.Subtotal;
                saleDetailLinq.HeadBoard_SaleId = saleDetail.HeadBoard_SaleId;
                using (DataClasses1DataContext contexto = new DataClasses1DataContext())
                {
                    contexto.Sale_Detail.InsertOnSubmit(saleDetailLinq);
                    contexto.SubmitChanges();

                    ProductDataLinQ.UpdateStock(saleDetail.Product.Id, saleDetail.Quantity);
                }
                saleDetail.Id = saleDetailLinq.Id;
                return saleDetail;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating new sale detail: " + ex.Message);
            }
        }
    }
}

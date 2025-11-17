using PointOfSale.Data;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;


namespace PointOfSale.DataLinQ
{
    public static class HeadBoard_SaleDataLinq
    {
        public static HeadBoard_SaleEntities NewSale(HeadBoard_SaleEntities sale)
        {
            try
            {
                using (var scope = new TransactionScope())
                {
                    // ===== CABECERA =====
                    HeadBoard_Sale saleLinq = new HeadBoard_Sale
                    {
                        Id = sale.Id,
                        SaleDate = sale.SaleDate,
                        CustomerId = sale.Customer.Id,
                        InvoiceNumber = sale.InvoiceNumber
                    };

                    using (var context = new DataClasses1DataContext())
                    {
                        context.HeadBoard_Sale.InsertOnSubmit(saleLinq);
                        context.SubmitChanges();
                    }

                    sale.Id = saleLinq.Id;

                    
                    foreach (var detail in sale.SaleDetails)
                    {
                        detail.HeadBoard_SaleId = sale.Id;
                        Sale_DetailDataLinq.NewSaleDetail(detail);
                    }

                    scope.Complete();

                    return sale;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating new sale: " + ex.Message);
            }
        }

        public static int GetNextInvoiceNumber()
        {
            using (DataClasses1DataContext contexto = new DataClasses1DataContext())
            {

                int lastId = contexto.HeadBoard_Sale
                    .OrderByDescending(s => s.Id)
                    .Select(s => s.Id)
                    .FirstOrDefault();

                return lastId + 1;
            }
        }
    }
}


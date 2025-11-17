using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Data
{
    public static class SalesHistoryDataLinq
    {
            public static List<SalesHistorySummaryEntities> GetSalesSummary()
            {
                using (DataClasses1DataContext context = new DataClasses1DataContext())
                {
                    var query = from v in context.vw_SalesHistorySummary
                                select new SalesHistorySummaryEntities
                                {
                                    SaleId = v.SaleId,
                                    InvoiceNumber = v.InvoiceNumber,
                                    SaleDate = v.SaleDate,
                                    CustomerFullName = v.CustomerFullName,
                                    SubtotalSale = (double)v.SubtotalSale,
                                    VATSale = (double)v.VATSale,
                                    TotalSale = (double)v.TotalSale
                                };
                    return query.ToList();
                }
            }
        public static List<SalesHistoryDetailEntities> GetSalesDetailsBySaleId(int saleId)
        {
            using (DataClasses1DataContext context = new DataClasses1DataContext())
            {
                var query = from v in context.vw_SalesHistoryDetail
                            where v.SaleId == saleId
                            select new SalesHistoryDetailEntities
                            {
                                ProductName = v.ProductName,
                                Brand = v.Brand,
                                Presentation = v.Presentation,
                                Quantity = v.Quantity,
                                UnitPrice = (double)v.UnitPrice,
                                Subtotal = (double)v.Subtotal
                            };
                return query.ToList();
            }
        }
        public static List<SalesHistorySummaryEntities> GetSalesSummaryPaged(int page, int pageSize, out int totalRecords)
        {
            using (DataClasses1DataContext context = new DataClasses1DataContext())
            {
                var query = from v in context.vw_SalesHistorySummary
                            select new SalesHistorySummaryEntities
                            {
                                SaleId = v.SaleId,
                                InvoiceNumber = v.InvoiceNumber,
                                SaleDate = v.SaleDate,
                                CustomerFullName = v.CustomerFullName,
                                SubtotalSale = (double)v.SubtotalSale,
                                VATSale = (double)v.VATSale,
                                TotalSale = (double)v.TotalSale
                            };

                totalRecords = query.Count();

                return query
                    .OrderByDescending(x => x.SaleDate) 
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
            }
        }


    }
}

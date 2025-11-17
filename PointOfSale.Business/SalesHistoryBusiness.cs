using PointOfSale.Data;
using PointOfSale.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Business
{
    public static class SalesHistoryBusiness
    {
        public static List<SalesHistorySummaryEntities> GetSalesSummary()
        {
            return SalesHistoryDataLinq.GetSalesSummary();
        }

        public static List<SalesHistoryDetailEntities> GetSalesDetailsBySaleId(int saleId)
        {
            return SalesHistoryDataLinq.GetSalesDetailsBySaleId(saleId);
        }
        public static List<SalesHistorySummaryEntities> GetSalesSummaryPaged(int page, int pageSize, out int totalRecords)
        {
            return SalesHistoryDataLinq.GetSalesSummaryPaged(page, pageSize, out totalRecords);
        }
    }
}

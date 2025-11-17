using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class SalesHistorySummaryEntities
    {
        public int SaleId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public string CustomerFullName { get; set; }
        public double SubtotalSale { get; set; }
        public double VATSale { get; set; }
        public double TotalSale { get; set; }

    }
}

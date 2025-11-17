using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class SalesHistoryDetailEntities
    {
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public string Presentation { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Subtotal { get; set; }
    }
}

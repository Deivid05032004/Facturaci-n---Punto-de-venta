using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Entities
{
    public class HeadBoard_SaleEntities
    {
        public int Id { get; set; } 
        public DateTime SaleDate { get; set; }  
        public CustomerEntities Customer { get; set; }  
        public string InvoiceNumber { get; set; }  
        public List<Sale_DetailEntities> SaleDetails { get; set; }  

    }
}

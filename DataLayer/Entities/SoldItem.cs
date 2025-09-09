using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entities
{
    public class SoldItem
    {
        public int SoldItemId { get; set; }
        public int StoreProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }

        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;

        public DateTime SoldDate { get; set; } = DateTime.UtcNow;

        public StoreProduct StoreProduct { get; set; } = null!;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entities
{
    public class CartItem
    {
        public int CartItemId { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public int StoreProductId { get; set; }
        public int Quantity { get; set; }

        public StoreProduct StoreProduct { get; set; } = null!;
    }
}

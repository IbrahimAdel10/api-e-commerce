using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.DTOs
{
    public class StoreProductCreateDTO
    {
        public int StoreId { get; set; }
        public int ProductId { get; set; } 
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

}

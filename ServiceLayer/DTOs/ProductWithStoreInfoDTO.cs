using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.DTOs
{
    public class ProductWithStoreInfoDTO
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int StoreProductId { get; set; }   
        public int Stock { get; set; }

        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
    }
}

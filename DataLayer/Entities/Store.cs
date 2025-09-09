using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entities
{
    public class Store
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string? StoreLocation { get; set; }
        public bool IsPrimary { get; set; } = false;

        public ICollection<StoreProduct> StoreProducts { get; set; } = new List<StoreProduct>();
    }
}

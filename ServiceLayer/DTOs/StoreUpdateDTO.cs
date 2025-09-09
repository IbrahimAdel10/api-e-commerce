using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.DTOs
{
    public class StoreUpdateDTO
    {
        public string StoreName { get; set; } = string.Empty;
        public string? StoreLocation { get; set; }
        public bool IsPrimary { get; set; }
    }
}

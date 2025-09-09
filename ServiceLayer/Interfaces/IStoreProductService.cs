using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;

namespace ServiceLayer.Interfaces
{
    public interface IStoreProductService
    {
        Task<IEnumerable<StoreProduct>> GetProductsByStoreIdAsync(int storeId);
        Task AddStoreProductAsync(StoreProduct storeProduct);
        Task UpdateStoreProductAsync(StoreProduct storeProduct);
        Task DeleteStoreProductAsync(int id);
        Task<StoreProduct?> GetByIdAsync(int id);

    }
}

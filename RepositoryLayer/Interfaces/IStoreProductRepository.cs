using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;
using RepositoryLayer.NewFolder;

namespace RepositoryLayer.Interfaces
{
    public interface IStoreProductRepository : IGenericRepository<StoreProduct>
    {
        Task<IEnumerable<StoreProduct>> GetProductsByStoreIdWithProductAsync(int storeId);
        Task<StoreProduct?> GetByIdAsync(int id);

    }
}

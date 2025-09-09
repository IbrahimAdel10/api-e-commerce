using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Context;
using DataLayer.Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Interfaces;
using RepositoryLayer.NewFolder;

namespace RepositoryLayer.Repositories
{
    public class StoreProductRepository : GenericRepository<StoreProduct>, IStoreProductRepository
    {
        private readonly AppDbContext _context;

        public StoreProductRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StoreProduct>> GetProductsByStoreIdWithProductAsync(int storeId)
        {
            return await _context.StoreProducts
                .Include(sp => sp.Product)
                .Where(sp => sp.StoreId == storeId)
                .ToListAsync();
        }

        public async Task<StoreProduct?> GetByIdAsync(int id)
        {
            return await _context.StoreProducts
                .Include(sp => sp.Product)
                .FirstOrDefaultAsync(sp => sp.StoreProductId == id);
        }

    }
}

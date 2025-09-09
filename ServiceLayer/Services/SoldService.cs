using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Context;
using DataLayer.Entities;
using RepositoryLayer.Interfaces;
using ServiceLayer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ServiceLayer.Services
{
    public class SoldService : ISoldService
    {
        private readonly ISoldItemRepository _soldRepo;
        private readonly AppDbContext _context;

        public SoldService(ISoldItemRepository soldRepo, AppDbContext context)
        {
            _soldRepo = soldRepo;
            _context = context;
        }

        public async Task<IEnumerable<SoldItem>> GetAllSoldAsync()
        {
            return await _context.SoldItems.Include(s => s.StoreProduct)
                                           .ThenInclude(p => p.Product)
                                           .Include(s => s.StoreProduct.Store)
                                           .ToListAsync();
        }

        public async Task<SoldItem> AddSoldItemAsync(SoldItem item)
        {
            await _soldRepo.AddAsync(item);
            return item;
        }
    }
}

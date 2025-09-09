using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;
using RepositoryLayer.Interfaces;
using ServiceLayer.Interfaces;

namespace ServiceLayer.Services
{
    public class StoreService : IStoreService
    {
        private readonly IStoreRepository _storeRepo;

        public StoreService(IStoreRepository storeRepo)
        {
            _storeRepo = storeRepo;
        }

        public async Task<IEnumerable<Store>> GetAllStoresAsync() => await _storeRepo.GetAllAsync();

        public async Task<Store?> GetStoreByIdAsync(int id) => await _storeRepo.GetByIdAsync(id);

        public async Task AddStoreAsync(Store store) => await _storeRepo.AddAsync(store);

        public async Task UpdateStoreAsync(Store store) => await _storeRepo.UpdateAsync(store);

        public async Task DeleteStoreAsync(int id) => await _storeRepo.DeleteAsync(id);
    }
}

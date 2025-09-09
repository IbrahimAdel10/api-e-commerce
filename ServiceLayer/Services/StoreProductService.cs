using DataLayer.Context;
using DataLayer.Entities;
using RepositoryLayer.Interfaces;
using ServiceLayer.Interfaces;

namespace ServiceLayer.Services
{
    public class StoreProductService : IStoreProductService
    {
        private readonly IStoreProductRepository _storeProductRepo;

        public StoreProductService(IStoreProductRepository storeProductRepo)
        {
            _storeProductRepo = storeProductRepo;
        }

        public async Task<IEnumerable<StoreProduct>> GetProductsByStoreIdAsync(int storeId) =>
            await _storeProductRepo.GetProductsByStoreIdWithProductAsync(storeId);

        public async Task AddStoreProductAsync(StoreProduct storeProduct) =>
            await _storeProductRepo.AddAsync(storeProduct);

        public async Task UpdateStoreProductAsync(StoreProduct storeProduct) =>
            await _storeProductRepo.UpdateAsync(storeProduct);

        public async Task DeleteStoreProductAsync(int id) =>
            await _storeProductRepo.DeleteAsync(id);

        public async Task<StoreProduct?> GetByIdAsync(int id) =>
    await _storeProductRepo.GetByIdAsync(id);

    }




}

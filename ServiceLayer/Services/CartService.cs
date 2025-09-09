using DataLayer.Context;
using DataLayer.Entities;
using Microsoft.EntityFrameworkCore;
using RepositoryLayer.Interfaces;
using ServiceLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceLayer.Services
{
    public class CartService : ICartService
    {
        private readonly ICartItemRepository _cartRepo;
        private readonly AppDbContext _context; 
        public CartService(ICartItemRepository cartRepo, AppDbContext context)
        {
            _cartRepo = cartRepo;
            _context = context;
        }

        public async Task<IEnumerable<CartItem>> GetCartBySessionAsync(string sessionId) =>
            await _cartRepo.FindAsync(c => c.SessionId == sessionId);

        public async Task AddToCartAsync(string sessionId, int storeProductId, int quantity)
        {
            var item = new CartItem
            {
                SessionId = sessionId,
                StoreProductId = storeProductId,
                Quantity = quantity
            };
            await _cartRepo.AddAsync(item);
        }

        public async Task RemoveFromCartAsync(int cartItemId) =>
            await _cartRepo.DeleteAsync(cartItemId);
        public async Task<CartItem> BuyAsync(string sessionId, int productId, int quantity)
        {
            var product = await _context.StoreProducts
                .Include(p => p.Product)
                .FirstOrDefaultAsync(p => p.StoreProductId == productId);

            if (product == null)
                throw new InvalidOperationException("Product not found.");

            if (product.Stock < quantity)
                throw new InvalidOperationException("Not enough stock.");

            product.Stock -= quantity;
            await _context.SaveChangesAsync(); 

            var cartItems = await _cartRepo.FindAsync(c => c.SessionId == sessionId && c.StoreProductId == productId);
            if (cartItems.Any())
            {
                await _cartRepo.DeleteAsync(cartItems.First().CartItemId);
            }

            return new CartItem
            {
                CartItemId = cartItems.FirstOrDefault()?.CartItemId ?? 0,
                SessionId = sessionId,
                StoreProductId = productId,
                Quantity = quantity,
                StoreProduct = product
            };
        }



    }
}

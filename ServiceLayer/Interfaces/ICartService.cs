using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;

namespace ServiceLayer.Interfaces
{
    public interface ICartService
    {
        Task<IEnumerable<CartItem>> GetCartBySessionAsync(string sessionId);
        Task AddToCartAsync(string sessionId, int storeProductId, int quantity);
        Task RemoveFromCartAsync(int cartItemId);

        Task<CartItem> BuyAsync(string sessionId, int productId, int quantity);

    }
}

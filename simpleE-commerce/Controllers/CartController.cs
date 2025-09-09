using AutoMapper;
using DataLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceLayer.DTOs;
using ServiceLayer.Interfaces;
using ServiceLayer.Services;

namespace simpleE_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IMapper _mapper;
        private readonly ISoldService _soldService; 

        public CartController(ICartService cartService, IMapper mapper, ISoldService soldService)
        {
            _cartService = cartService;
            _mapper = mapper;
            _soldService = soldService;

        }

        [HttpGet("session/{sessionId}")]
        public async Task<IActionResult> GetCart(string sessionId)
        {
            var cartItems = await _cartService.GetCartBySessionAsync(sessionId);
            var cartItemDtos = _mapper.Map<IEnumerable<CartItemDTO>>(cartItems);
            return Ok(cartItemDtos);
        }

        [HttpPost("{sessionId}")]
        public async Task<IActionResult> AddToCart(string sessionId, [FromBody] CartItemCreateDTO dto)
        {
            await _cartService.AddToCartAsync(sessionId, dto.ProductId, dto.Quantity);
            return Ok();
        }

        [HttpDelete("{cartItemId}")]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
            return Ok();
        }

        [HttpPost("buy")]
        public async Task<IActionResult> Buy([FromBody] CartItemCreateDTO dto)
        {
            try
            {
                var cartItem = await _cartService.BuyAsync(dto.SessionId, dto.ProductId, dto.Quantity);
                return Ok(cartItem);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutDTO dto)
        {
            try
            {
                var cartItem = await _cartService.BuyAsync(dto.SessionId, dto.StoreProductId, dto.Quantity);

                var soldItem = new SoldItem
                {
                    StoreProductId = dto.StoreProductId,   
                    Quantity = dto.Quantity,
                    TotalPrice = cartItem.StoreProduct.Price * dto.Quantity,
                    CustomerName = dto.CustomerName,
                    CustomerEmail = dto.CustomerEmail,
                    CustomerPhone = dto.CustomerPhone,
                    CustomerAddress = dto.CustomerAddress,
                    SoldDate = DateTime.UtcNow
                };

                await _soldService.AddSoldItemAsync(soldItem);

                return Ok(soldItem);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }







    }
}

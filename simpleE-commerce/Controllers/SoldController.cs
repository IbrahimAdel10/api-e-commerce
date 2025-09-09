using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Interfaces;

namespace simpleE_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoldController : ControllerBase
    {
        private readonly ISoldService _soldService;

        public SoldController(ISoldService soldService)
        {
            _soldService = soldService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var soldItems = await _soldService.GetAllSoldAsync();
            var result = soldItems.Select(s => new
            {
                ProductName = s.StoreProduct.Product.ProductName,
                StoreName = s.StoreProduct.Store.StoreName,
                Quantity = s.Quantity,
                TotalPrice = s.TotalPrice,
                CustomerName = s.CustomerName,
                CustomerEmail = s.CustomerEmail,
                CustomerPhone = s.CustomerPhone,
                CustomerAddress = s.CustomerAddress,
                SoldDate = s.SoldDate
            });

            return Ok(result);
        }
    }
}

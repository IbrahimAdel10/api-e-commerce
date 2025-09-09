using AutoMapper;
using DataLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.DTOs;
using ServiceLayer.Interfaces;

namespace simpleE_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoreProductController : ControllerBase
    {
        private readonly IStoreProductService _storeProductService;
        private readonly IMapper _mapper;

        public StoreProductController(IStoreProductService storeProductService, IMapper mapper)
        {
            _storeProductService = storeProductService;
            _mapper = mapper;
        }

        [HttpGet("store/{storeId}")]
        public async Task<IActionResult> GetProductsByStoreId(int storeId)
        {
            var storeProducts = await _storeProductService.GetProductsByStoreIdAsync(storeId);
            var result = _mapper.Map<IEnumerable<ProductWithStoreInfoDTO>>(storeProducts);
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> AddStoreProduct([FromBody] StoreProductCreateDTO dto)
        {
            var storeProduct = _mapper.Map<StoreProduct>(dto);
            await _storeProductService.AddStoreProductAsync(storeProduct);

            return Ok(storeProduct);
        }




        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStoreProduct(int id, [FromBody] StoreProductUpdateDTO dto)
        {
            var existing = await _storeProductService.GetByIdAsync(id);
            if (existing == null) return NotFound();

            _mapper.Map(dto, existing);

            await _storeProductService.UpdateStoreProductAsync(existing);
            return Ok();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStoreProduct(int id)
        {
            await _storeProductService.DeleteStoreProductAsync(id);
            return Ok();
        }
    }
}

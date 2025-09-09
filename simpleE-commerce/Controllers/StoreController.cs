using AutoMapper;
using DataLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.DTOs;
using ServiceLayer.Interfaces;

namespace simpleE_commerce.Controllers
{
    // Controller
    [ApiController]
    [Route("api/[controller]")]
    public class StoreController : ControllerBase
    {
        private readonly IStoreService _storeService;
        private readonly IMapper _mapper;

        public StoreController(IStoreService storeService, IMapper mapper)
        {
            _storeService = storeService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stores = await _storeService.GetAllStoresAsync();
            var storeDTOs = _mapper.Map<IEnumerable<StoreDTO>>(stores);
            return Ok(storeDTOs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var store = await _storeService.GetStoreByIdAsync(id);
            if (store == null) return NotFound();

            var storeDTO = _mapper.Map<StoreDTO>(store);
            return Ok(storeDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Create(StoreCreateDTO storeCreateDTO)
        {
            var store = _mapper.Map<Store>(storeCreateDTO);
            await _storeService.AddStoreAsync(store);

            var storeDTO = _mapper.Map<StoreDTO>(store);
            return CreatedAtAction(nameof(GetById), new { id = store.StoreId }, storeDTO);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StoreUpdateDTO storeUpdateDTO)
        {
            var existingStore = await _storeService.GetStoreByIdAsync(id);
            if (existingStore == null) return NotFound();

            _mapper.Map(storeUpdateDTO, existingStore);
            await _storeService.UpdateStoreAsync(existingStore);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingStore = await _storeService.GetStoreByIdAsync(id);
            if (existingStore == null) return NotFound();

            await _storeService.DeleteStoreAsync(id);
            return NoContent();
        }
    }

}

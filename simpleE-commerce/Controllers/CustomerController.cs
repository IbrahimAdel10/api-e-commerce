using AutoMapper;
using DataLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.DTOs;
using ServiceLayer.Interfaces;

namespace simpleE_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public CustomerController(ICustomerService customerService, IMapper mapper)
        {
            _customerService = customerService;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] CustomerCreateDTO dto)
        {
            var customer = _mapper.Map<Customer>(dto);
            var created = await _customerService.RegisterAsync(customer, dto.Password);
            if (created == null) return BadRequest("Email already exists.");

            return Ok(_mapper.Map<CustomerDTO>(created));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] CustomerLoginDTO dto)
        {
            var customer = await _customerService.LoginAsync(dto.Email, dto.Password);
            if (customer == null) return Unauthorized("Invalid credentials.");

            return Ok(_mapper.Map<CustomerDTO>(customer));
        }
    }
}

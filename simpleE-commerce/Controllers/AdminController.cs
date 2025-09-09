using DataLayer.Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceLayer.Interfaces;
using ServiceLayer.Interfaces;  
using RepositoryLayer.Interfaces; 
using DataLayer.Entities; 

namespace simpleE_commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Admin admin, [FromQuery] string password)
        {
            var result = await _adminService.RegisterAsync(admin, password);
            if (result == null) return BadRequest("Email already exists.");
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AdminLoginDto login)
        {
            var admin = await _adminService.LoginAsync(login.Email, login.Password);
            if (admin == null) return Unauthorized();
            return Ok(admin);
        }

        public class AdminLoginDto
        {
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

    }
}

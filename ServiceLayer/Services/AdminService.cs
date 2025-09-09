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
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _adminRepo;

        public AdminService(IAdminRepository adminRepo)
        {
            _adminRepo = adminRepo;
        }

        public async Task<Admin?> RegisterAsync(Admin admin, string password)
        {
            var existing = await _adminRepo.GetByEmailAsync(admin.Email);
            if (existing != null) return null;

            admin.Password = password;
            await _adminRepo.AddAsync(admin);
            return admin;
        }

        public async Task<Admin?> LoginAsync(string email, string password)
        {
            var admin = await _adminRepo.GetByEmailAsync(email);
            if (admin == null) return null;

            return admin.Password == password ? admin : null;
        }
    }
}

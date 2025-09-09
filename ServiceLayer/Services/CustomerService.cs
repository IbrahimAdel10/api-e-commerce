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
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerService(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<Customer?> RegisterAsync(Customer customer, string password)
        {
            var existing = await _customerRepo.GetByEmailAsync(customer.Email);
            if (existing != null) return null;

            customer.PasswordHash = password;

            await _customerRepo.AddAsync(customer);
            return customer;
        }

        public async Task<Customer?> LoginAsync(string email, string password)
        {
            var customer = await _customerRepo.GetByEmailAsync(email);
            if (customer == null) return null;

            return customer.PasswordHash == password ? customer : null;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync() =>
            await _customerRepo.GetAllAsync();
    }
}

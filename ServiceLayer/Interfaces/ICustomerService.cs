using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;

namespace ServiceLayer.Interfaces
{
    public interface ICustomerService
    {
        Task<Customer?> RegisterAsync(Customer customer, string password);
        Task<Customer?> LoginAsync(string email, string password);
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
    }
}

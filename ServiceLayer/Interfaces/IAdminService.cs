using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Entities;

namespace ServiceLayer.Interfaces
{
    public interface IAdminService
    {
        Task<Admin?> RegisterAsync(Admin admin, string password);
        Task<Admin?> LoginAsync(string email, string password);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Context;
using DataLayer.Entities;
using RepositoryLayer.Interfaces;

namespace RepositoryLayer.Repositories
{
    public class SoldItemRepository : GenericRepository<SoldItem>, ISoldItemRepository
    {
        public SoldItemRepository(AppDbContext context) : base(context) { }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Context;
using DataLayer.Entities;
using RepositoryLayer.Interfaces;
using RepositoryLayer.NewFolder;

namespace RepositoryLayer.Repositories
{
    public class StoreRepository : GenericRepository<Store>, IStoreRepository
    {
        public StoreRepository(AppDbContext context) : base(context) { }
    }
}

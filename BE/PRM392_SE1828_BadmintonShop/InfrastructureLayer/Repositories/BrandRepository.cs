using DomainLayer.Entities;
using DomainLayer.InterfaceRepository;
using InfrastructureLayer.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repositories
{
    public class BrandRepository : GenericRepository<Brand>, IBrandRepository
    {
        public BrandRepository(BadmintonDbContext context) : base(context)
        {
        }

        public async Task<Brand?> GetBySlugAsync(string slug)
        {
            return await _dbSet.FirstOrDefaultAsync(b => b.Slug == slug);
        }

        public async Task<IEnumerable<Brand>> GetActiveBrandsAsync()
        {
            return await _dbSet.Where(b => b.IsActive).ToListAsync();
        }
    }
}

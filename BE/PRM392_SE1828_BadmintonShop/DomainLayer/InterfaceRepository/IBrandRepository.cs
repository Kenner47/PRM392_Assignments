using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.InterfaceRepository
{
    public interface IBrandRepository : IGenericRepository<Brand>
    {
        Task<Brand?> GetBySlugAsync(string slug);
        Task<IEnumerable<Brand>> GetActiveBrandsAsync();
    }
}

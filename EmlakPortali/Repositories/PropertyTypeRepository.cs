using EmlakPortali.Models;
using EmlakPortali.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class PropertyTypeRepository : GenericRepository<PropertyType>
    {
        public PropertyTypeRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<PropertyType?> GetByPropertyTypeName(string propertyTypeName)
        {
            return await _context.PropertyTypes
                .FirstOrDefaultAsync(pt => pt.Name.ToLower() == propertyTypeName.ToLower());
        }
    }
}

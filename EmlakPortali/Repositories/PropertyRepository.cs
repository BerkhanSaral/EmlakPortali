using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;
using static EmlakPortali.Models.ApplicationDbContext;

namespace EmlakPortali.Repositories
{
    public class PropertyRepository : GenericRepository<Property>
    {
        public PropertyRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<List<Property>> GetAllPropertyAsync()
        {
            return await _context.Properties
                .Include(p => p.PropertyType)  // İlan tipi
                .Include(p => p.AppUser)       // İlan sahibi
                .Include(p => p.District)      // İlçe
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<List<Property>> GetByUserNameAsync(string username)
        {
            return await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.District)
                .Include(p => p.PropertyType)
                .Include(p => p.AppUser)
                .Where(p => p.AppUser.UserName == username)
                .ToListAsync();
        }

    }
}

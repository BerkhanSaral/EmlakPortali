using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class DistrictRepository : GenericRepository<District>
    {
        public DistrictRepository(ApplicationDbContext context) : base(context)
        {
        }

      
        public async Task<District?> GetByDistrictName(string districtName)
        {
            return await _context.Districts
                .FirstOrDefaultAsync(d => d.Name.ToLower() == districtName.ToLower());
        }

        public async Task<IEnumerable<District>> GetByCityIdAsync(int cityId)
        {
            return await _context.Districts
                .Where(d => d.CityId == cityId)
                .ToListAsync();
        }
    }
}

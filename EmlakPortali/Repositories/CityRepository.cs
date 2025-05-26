using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class CityRepository : GenericRepository<City>
    {
        public CityRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<City?> FindByNameAsync(string cityName)
        {
            return await _context.Cities
                .FirstOrDefaultAsync(c => c.Name.ToLower() == cityName.ToLower());
        }

    }
}

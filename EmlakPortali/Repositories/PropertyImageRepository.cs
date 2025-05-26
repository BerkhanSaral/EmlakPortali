using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Repositories
{
    public class PropertyImageRepository : GenericRepository<PropertyImage>
    {
        public PropertyImageRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

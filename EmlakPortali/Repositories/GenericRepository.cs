using EmlakPortali.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static EmlakPortali.Models.ApplicationDbContext;

namespace EmlakPortali.Repositories
{
    public class GenericRepository<T> where T : class
    {
        public readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();  // SaveChangesAsync çağrılıyor

        }

        public async Task UpdateAsync(T entity)
        {
            // 1) Var olan kaydı önce veritabanından çek
            var key = _context.Model
                .FindEntityType(typeof(T))!
                .FindPrimaryKey()!;

            // Birincil anahtar değerlerini entity’den oku
            var keyValues = key.Properties
                .Select(p => p.PropertyInfo!.GetValue(entity))
                .ToArray();

            var existing = await _dbSet.FindAsync(keyValues);
            if (existing == null)
                throw new InvalidOperationException("Entity not found");

            // 2) Sadece alan değerlerini kopyala (Id değişmez)
            _context.Entry(existing).CurrentValues.SetValues(entity);

            // 3) Kaydet
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
        public IQueryable<T> Where(Expression<Func<T, bool>> expression)
        {
            return _dbSet.Where(expression);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Interfaces;

namespace WebApplication1.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ITIDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ITIDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> GetQueryable() => _dbSet.AsQueryable();

        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

     //  public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
     //
     //  public void Update(T entity) => _dbSet.Update(entity);
     //
     //  public void Delete(T entity) => _dbSet.Remove(entity);
    }
}
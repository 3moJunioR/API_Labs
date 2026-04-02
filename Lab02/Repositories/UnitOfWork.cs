using WebApplication1.Data;
using WebApplication1.Interfaces;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ITIDbContext _context;
        public IGenericRepository<Student> Students { get; private set; }
        public IGenericRepository<Department> Departments { get; private set; }

        public UnitOfWork(ITIDbContext context)
        {
            _context = context;
            Students = new GenericRepository<Student>(_context);
            Departments = new GenericRepository<Department>(_context);
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose(); //baDispose any obj after use it to free resources
    }
}
using WebApplication1.Models;

namespace WebApplication1.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Department> Departments { get; }
        Task<int> CompleteAsync();
    }
}
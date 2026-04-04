namespace WebApplication1.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> GetQueryable();
        Task<T> GetByIdAsync(int id);
      //  Task AddAsync(T entity);
      //  void Update(T entity);
      //  void Delete(T entity);
    }
}
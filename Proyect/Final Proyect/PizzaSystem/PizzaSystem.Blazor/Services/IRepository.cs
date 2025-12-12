
namespace PizzaSystem.Blazor.Services
{
    public interface IRepository<T> where T : class
    {
        Task<bool> DeleteAsync(string endpoint, int id);
        Task<List<T>?> GetAllAsync(string endpoint);
        Task<T?> GetByIdAsync(string endpoint, int id);
        Task<bool> InsertAsync(string endpoint, T item);
        Task<bool> UpdateAsync(string endpoint, int id, T item);
    }
}
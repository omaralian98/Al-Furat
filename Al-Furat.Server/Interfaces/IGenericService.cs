using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGenericService<T> where T : Entity
{
    public Task<List<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(int id);
    public Task<T> CreateAsync(T entity);
    public Task<T> UpdateAsync(T entity);
    public Task<bool> DeleteAsync(int id);
    public Task<bool> ExistsAsync(int id);
} 
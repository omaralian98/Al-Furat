using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGenericService<TEntity> : IGenericService<TEntity, TEntity> where TEntity : Entity;

public interface IGenericService<in TEntity, TDto> where TEntity : Entity
{
    public Task<List<TDto>> GetAllAsync();
    public Task<TDto?> GetByIdAsync(int id);
    public Task<TDto> CreateAsync(TEntity entity);
    public Task<TDto> UpdateAsync(TEntity entity);
    public Task<bool> DeleteAsync(int id);
    public Task<bool> ExistsAsync(int id);
} 
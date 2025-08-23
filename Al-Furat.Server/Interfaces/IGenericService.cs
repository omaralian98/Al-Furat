using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGenericService<TEntity> : IGenericService<TEntity, TEntity, TEntity, TEntity> where TEntity : Entity;
public interface IGenericService<in TEntity, TReturnDto> : IGenericService<TEntity, TReturnDto, TEntity, TEntity> where TEntity : Entity;
public interface IGenericService<in TEntity, TReturnDto, in TUpdateDto> : IGenericService<TEntity, TReturnDto, TUpdateDto, TUpdateDto> where TEntity : Entity;

public interface IGenericService<in TEntity, TReturnDto, in TUpdateDto, in TCreateDto> where TEntity : Entity
{
    public Task<List<TReturnDto>> GetAllAsync();
    public Task<TReturnDto?> GetByIdAsync(int id);
    public Task<TReturnDto> CreateAsync(TCreateDto createDto);
    public Task<TReturnDto> UpdateAsync(TUpdateDto updateDto);
    public Task<bool> DeleteAsync(int id);
    public Task<bool> ExistsAsync(int id);
} 
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IGenericService<TEntity> : IGenericService<TEntity, TEntity, TEntity, TEntity> where TEntity : Entity;
public interface IGenericService<in TEntity, TReturnDto> : IGenericService<TEntity, TReturnDto, TEntity, TEntity> where TEntity : Entity;
public interface IGenericService<in TEntity, TReturnDto, in TUpdateDto> : IGenericService<TEntity, TReturnDto, TUpdateDto, TUpdateDto> where TEntity : Entity;

public interface IGenericService<in TEntity, TReturnDto, in TUpdateDto, in TCreateDto> where TEntity : Entity
{
    public Task<PagedResultDto<TReturnDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default);
    public Task<TReturnDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<TReturnDto> CreateAsync(TCreateDto createDto, CancellationToken cancellationToken = default);
    public Task<TReturnDto> UpdateAsync(TUpdateDto updateDto, CancellationToken cancellationToken = default);
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
} 
using Al_Furat.Contracts.Dtos;

namespace Al_Furat.Contracts.Interfaces;

public interface IGenericService<TReturnDto> : IGenericService<TReturnDto, TReturnDto, TReturnDto>;

public interface IGenericService<TReturnDto, in TUpdateDto> : IGenericService<TReturnDto, TUpdateDto, TUpdateDto>;

public interface IGenericService<TReturnDto, in TUpdateDto, in TCreateDto>
{
    public Task<PagedResultDto<TReturnDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default);
    public Task<TReturnDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<TReturnDto> CreateAsync(TCreateDto createDto, CancellationToken cancellationToken = default);
    public Task<TReturnDto> UpdateAsync(TUpdateDto updateDto, CancellationToken cancellationToken = default);
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
} 
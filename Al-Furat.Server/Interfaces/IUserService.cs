using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.User;

namespace Al_Furat.Server.Interfaces;

public interface IUserService
{
    public Task<UserDto> CreateAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    public Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    public Task<PagedResultDto<UserDto>> GetAllAsync(QueryParametersDto parameters,
        CancellationToken cancellationToken = default);

    public Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<UserDto> UpdateUserAsync(UpdateUserDto request, CancellationToken cancellationToken = default);
    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
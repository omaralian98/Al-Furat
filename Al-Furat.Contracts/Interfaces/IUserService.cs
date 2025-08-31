using Al_Furat.Contracts.Dtos.User;

namespace Al_Furat.Contracts.Interfaces;

public interface IUserService : IGenericService<UserDto, UpdateUserDto, RegisterRequest>
{
    public Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
namespace Al_Furat.Contracts.Dtos.User;

public record UpdateUserDto(int Id, string? NewUsername, string? NewPassword, string? CurrentPassword);
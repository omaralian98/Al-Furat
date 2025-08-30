namespace Al_Furat.Server.Dtos.User;

public record UpdateUserDto(int Id, string? NewUsername, string? NewPassword, string? CurrentPassword);
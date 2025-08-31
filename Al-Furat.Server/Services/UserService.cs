using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.User;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Al_Furat.Server.Services;

public class UserService(
    ApplicationDbContext db,
    IPasswordHasher<User> hasher,
    IConfiguration config)
    : IUserService
{
    public async Task<UserDto> CreateAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username?.Trim();
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ArgumentException("Username and password are required.");
        }

        var exists = await db.Users.AnyAsync(u => u.Username == username, cancellationToken);
        if (exists)
        {
            throw new ArgumentException("Username already exists.");
        }

        var user = new User
        {
            Username = username
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Username);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username?.Trim() ?? string.Empty;

        var user = await db.Users.SingleOrDefaultAsync(u => u.Username == username, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var token = CreateJwt(user);
        return new AuthResponseDto(token, new UserDto(user.Id, user.Username));
    }

    public async Task<PagedResultDto<UserDto>> GetAllAsync(QueryParametersDto? parameters,
        CancellationToken cancellationToken = default)
    {
        var page = parameters?.PageNumber < 1 ? 1 : parameters?.PageNumber ?? 1;
        var size = parameters?.PageSize is < 1 or > 200 ? 20 : parameters?.PageSize ?? 20;

        var query = db.Users.AsNoTracking().AsQueryable();

        if (string.IsNullOrWhiteSpace(parameters?.SearchTerm) == false)
        {
            var search = parameters.SearchTerm.Trim();
            query = query.Where(u => u.Username.Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(u => u.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(u => new UserDto(u.Id, u.Username))
            .ToListAsync(cancellationToken);

        return PagedResultDto<UserDto>.Create(items, total, page, size);
    }

    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

        return user is null ? null : new UserDto(user.Id, user.Username);
    }

    public async Task<UserDto> UpdateAsync(UpdateUserDto request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) && string.IsNullOrWhiteSpace(request.NewUsername))
        {
            throw new ArgumentException("Invalid request, you must provide a new username or a password.");
        }

        if (string.IsNullOrWhiteSpace(request.CurrentPassword))
        {
            throw new ArgumentException("Invalid request, you must provide your current password to verify it's you.");
        }
        
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);
        if (user is null)
        {
            throw new ArgumentException("User not found.");
        }

        var verify = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verify == PasswordVerificationResult.Failed)
        {
            throw new ArgumentException("Current password is incorrect.");
        }
        
        
        if (string.IsNullOrWhiteSpace(request.NewUsername) == false)
        {
            var newUsername = request.NewUsername?.Trim();
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                throw new ArgumentException("New username is required.");
            }

            var exists = await db.Users.AnyAsync(u => u.Username == newUsername && u.Id != user.Id, cancellationToken);
            if (exists)
            {
                throw new ArgumentException("Username already exists.");
            }
            
            user.Username = newUsername;
        }

        if (string.IsNullOrWhiteSpace(request.CurrentPassword) == false)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                throw new ArgumentException("New password is required.");
            }

            user.PasswordHash = hasher.HashPassword(user, request.CurrentPassword);
        }

        await db.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.Username);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        if (user is null)
        {
            return false;
        }

        db.Users.Remove(user);
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await db.Users.AnyAsync(u => u.Id == id, cancellationToken);
    }

    private string CreateJwt(User user)
    {
        var key = config["Jwt:Key"];
        var issuer = config["Jwt:Issuer"];
        if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(issuer))
        {
            throw new InvalidOperationException("JWT configuration is missing. Ensure Jwt:Key and Jwt:Issuer are set.");
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        Claim[] claims =
        [
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new("name", user.Username)
        ];

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: null,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
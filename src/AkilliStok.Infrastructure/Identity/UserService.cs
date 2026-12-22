using AkilliStok.Application.Common.Exceptions;
using AkilliStok.Application.Common.Security;
using AkilliStok.Application.Features.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AkilliStok.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;

    public UserService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync(cancellationToken);

        var result = new List<UserDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(ToDto(user, roles.ToList()));
        }

        return result;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (!Roles.All.Contains(request.Role))
        {
            throw new InvalidRequestException($"Role must be one of: {string.Join(", ", Roles.All)}.");
        }

        var email = request.Email.Trim();

        if (await _userManager.FindByEmailAsync(email) is not null)
        {
            throw new ConflictException($"A user with email '{email}' already exists.");
        }

        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new InvalidRequestException(errors);
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        return ToDto(user, [request.Role]);
    }

    private static UserDto ToDto(AppUser user, IReadOnlyList<string> roles) => new(
        user.Id,
        user.Email!,
        user.FullName,
        user.IsActive,
        roles,
        user.CreatedAt);
}
namespace AkilliStok.Application.Features.Auth;

public record CurrentUserDto(
    Guid Id,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles);
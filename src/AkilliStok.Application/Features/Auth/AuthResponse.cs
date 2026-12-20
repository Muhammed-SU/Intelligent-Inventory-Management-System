namespace AkilliStok.Application.Features.Auth;

public record AuthResponse(
    string AccessToken,
    DateTime ExpiresAt,
    CurrentUserDto User);
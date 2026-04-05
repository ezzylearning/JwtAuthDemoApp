using JwtAuthDemoApp.Application;
using JwtAuthDemoApp.Models;

namespace JwtAuthDemoApp.Infrastructure
{
    public class AuthService(
        IJwtService jwtService,
        IUserService userService,
        ILogger<AuthService> logger) : IAuthService
    {
        public async Task<AuthResponse?> AuthenticateAsync(LoginRequest request)
        {
            var user = await userService.ValidateUserAsync(request.Username, request.Password);
            if (user == null)
            {
                logger.LogWarning("Authentication failed for username: {Username}", request.Username);
                return null;
            }

            var accessToken = jwtService.GenerateToken(user);

            return new AuthResponse
            {
                AccessToken = accessToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                User = new UserDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    Roles = user.Roles
                }
            };
        }
    }
}

using JwtAuthDemoApp.Models;

namespace JwtAuthDemoApp.Application
{
    public interface IAuthService
    {
        Task<AuthResponse?> AuthenticateAsync(LoginRequest request);
    }
}

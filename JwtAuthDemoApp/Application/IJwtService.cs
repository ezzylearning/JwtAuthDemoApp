using JwtAuthDemoApp.Models;

namespace JwtAuthDemoApp.Application
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
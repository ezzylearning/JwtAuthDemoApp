using JwtAuthDemoApp.Models;

namespace JwtAuthDemoApp.Application
{
    public interface IUserService
    {
        Task<User?> ValidateUserAsync(string username, string password);

        Task<User?> GetByIdAsync(int id);
    }
}

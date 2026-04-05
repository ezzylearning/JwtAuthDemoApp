using JwtAuthDemoApp.Application;
using JwtAuthDemoApp.Models;

namespace JwtAuthDemoApp.Infrastructure
{
    public class UserService : IUserService
    {
        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            if (username == "testuser" && password == "password")
            {
                return new User
                {
                    Id = 1,
                    Username = "testuser",
                    Email = "testuser@example.com"
                };
            }

            return null;
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return new User
            {
                Id = id,
                Username = "testuser",
                Email = "testuser@example.com"
            };
        }
    }
}

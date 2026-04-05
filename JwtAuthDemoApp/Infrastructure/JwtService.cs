using JwtAuthDemoApp.Application;
using JwtAuthDemoApp.Models;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuthDemoApp.Infrastructure
{
    public sealed class JwtService(
        IConfiguration config) : IJwtService
    {
        const int TokenLifetimeMinutes = 10;

        public string GenerateToken(User user)
        {
            var _issuer = config["Jwt:Issuer"]!;
            var _audience = config["Jwt:Audience"]!;
            var secretKey = Encoding.UTF8.GetBytes(config["Jwt:SigningKey"]!);

            var _key = new SymmetricSecurityKey(secretKey);
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
            var tokenHandler = new JwtSecurityTokenHandler();

            var claims = new List<Claim>
            {
                new (ClaimTypes.NameIdentifier, user.Id.ToString()),
                new (ClaimTypes.Name, user.Username),
                new (ClaimTypes.Email, user.Email)
            };

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(TokenLifetimeMinutes),
                signingCredentials: creds);

            return tokenHandler.WriteToken(token);
        }
    }
}

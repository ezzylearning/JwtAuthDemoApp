using JwtAuthDemoApp.Application;
using JwtAuthDemoApp.Infrastructure;
using JwtAuthDemoApp.Models;

using Microsoft.AspNetCore.Mvc;

namespace JwtAuthDemoApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await authService.AuthenticateAsync(request);

            if (response == null)
                return Unauthorized(new { message = "Invalid username or password" });


            return Ok(new
            {
                accessToken = response.AccessToken,
                expiresAt = response.ExpiresAt,
                user = response.User
            });
        }
    }
}

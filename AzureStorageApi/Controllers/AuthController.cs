using Microsoft.AspNetCore.Mvc;
using AzureStorageApi.Models;
using AzureStorageApi.Services;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        private readonly SessionService _sessionService;

        public AuthController(
            UserService userService,
            SessionService sessionService)
        {
            _userService = userService;
            _sessionService = sessionService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginRequest request)
        {
            var user =
                await _userService.GetUserAsync(
                    request.Login);

            if (user == null)
            {
                return Unauthorized(
                    "Invalid login");
            }

            if (user.Password != request.Password)
            {
                return Unauthorized(
                    "Invalid password");
            }

            string sessionId =
                await _sessionService.CreateSessionAsync(
                    request.Login);

            return Ok(new
            {
                sessionId
            });
        }

        [HttpDelete("logout/{login}")]
        public async Task<IActionResult> Logout(
            string login)
        {
            bool success =
                await _sessionService.LogoutAsync(
                    login);

            if (!success)
            {
                return NotFound();
            }

            return Ok("Logged out");
        }
    }
}
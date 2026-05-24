using Microsoft.AspNetCore.Mvc;
using AzureStorageApi.Models;
using AzureStorageApi.Services;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(
            UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequest request)
        {
            bool success =
                await _userService.RegisterAsync(
                    request.Login,
                    request.Password);

            if (!success)
            {
                return BadRequest(
                    "User already exists");
            }

            return Ok(
                "User created");
        }
    }
}
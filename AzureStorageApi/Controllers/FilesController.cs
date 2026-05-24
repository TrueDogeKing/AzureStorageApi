using Microsoft.AspNetCore.Mvc;
using AzureStorageApi.Models;
using AzureStorageApi.Services;

namespace AzureStorageApi.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly FileService _fileService;

        private readonly SessionService _sessionService;

        public FilesController(
            FileService fileService,
            SessionService sessionService)
        {
            _fileService = fileService;
            _sessionService = sessionService;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(
            FileUploadRequest request)
        {
            bool valid =
                await _sessionService.ValidateSessionAsync(
                    request.Login,
                    request.SessionId);

            if (!valid)
            {
                return Unauthorized();
            }

            await _fileService.UploadAsync(
                request.FileName,
                request.Content);

            return Ok("File uploaded");
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> Download(
            string name,
            [FromQuery] string login,
            [FromQuery] string sessionId)
        {
            bool valid =
                await _sessionService.ValidateSessionAsync(
                    login,
                    sessionId);

            if (!valid)
            {
                return Unauthorized();
            }

            string? content =
                await _fileService.DownloadAsync(name);

            if (content == null)
            {
                return NotFound();
            }

            return Ok(content);
        }
    }
}
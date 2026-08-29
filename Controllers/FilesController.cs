using FileUploadApi.Data;
using FileUploadApi.Models;
using FileUploadApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FileUploadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly BlobService _blobService;
        private readonly ApplicationDbContext _context;

        public UploadController(BlobService blobService, ApplicationDbContext context)
        {
            _blobService = blobService;
            _context = context;     
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please select a file.");
            }

            var blobUrl = await _blobService.UploadFileAsync(file);

            var fileMetadata = new FileMetadata
            {
                FileName = file.FileName,
                FileSize = file.Length,
                UploadTimestamp = DateTime.UtcNow,
                BlobUrl = blobUrl
            };

            _context.Files.Add(fileMetadata);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                FileName = file.FileName,
                FileSize = file.Length,
                UploadTimestamp = DateTime.UtcNow,
                BlobUrl = blobUrl
            });
        }

        [HttpGet("files")]
        public async Task<IActionResult> GetFiles()
        {
            var files = await _blobService.GetFilesAsync();

            return Ok(files);
        }
        
        [HttpGet("files/{fileName}")]
        public async Task<IActionResult> GetFileByName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return BadRequest("File name is required.");
            }

            var file = await _blobService.GetFileByNameAsync(fileName);

            if (file == null)
            {
                return NotFound(new
                {
                    Message = $"File '{fileName}' not found."
                });
            }

            return Ok(file);
        }
    }
}
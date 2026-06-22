using Microsoft.AspNetCore.Mvc;
using MyControllerApi.Services;
namespace MyControllerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase {
    private readonly IBlobStorageService _blobStorageService;

    public DocumentsController(IBlobStorageService blobStorageService) {
        _blobStorageService = blobStorageService;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument(IFormFile file) {
        if (file == null || file.Length == 0) return BadRequest("File is empty.");

        //we open our pipe to azure's pipe
        Stream stream = file.OpenReadStream();

        string uri = await _blobStorageService.UploadDocumentAsync(stream, file.FileName);

        return Ok(new { 
            message = "File uploaded to Azurite. (Azure Function will process this later).", 
            uri 
        });
    }
}
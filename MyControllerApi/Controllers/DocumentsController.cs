using Microsoft.AspNetCore.Mvc;
using MyControllerApi.Services;

namespace MyControllerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase 
{
    private readonly IBlobStorageService _blobStorageService;
    private readonly IAzureFunctionTest _azureFunctionTest; 
    private readonly IRagService _ragService;

    public DocumentsController(
        IBlobStorageService blobStorageService, 
        IAzureFunctionTest azureFunctionTest,
        IRagService ragService) 
    {
        _blobStorageService = blobStorageService;
        _azureFunctionTest = azureFunctionTest;
        _ragService = ragService;
    }

    /// <summary>
    /// 1. User uploads PDF. Controller saves to Blob Storage and returns 201.
    /// </summary>
    [HttpPost("upload")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UploadDocument(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("No file provided.");
        }

        using var blobStream = file.OpenReadStream();
        string blobUri = await _blobStorageService.UploadDocumentAsync(blobStream, file.FileName);

        /* 
            in a real production environment REMOVE the code below
            The controller return 201, and the real Azure Function 
         */
        
        // We open a NEW stream because the previous one was consumed by the Blob upload
        using var processingStream = file.OpenReadStream();
        int documentId = await _azureFunctionTest.ProcessAndIngestPdfAsync(processingStream, file.FileName);

        // 2. Return 201 Created as per your flow
        return StatusCode(StatusCodes.Status201Created, new 
        { 
            message = "Document uploaded and processed successfully.",
            documentId = documentId,
            blobUri = blobUri 
        });
    }

    /// <summary>
    /// 2. Chatbot receives question. Controller passes to Service Layer.
    /// </summary>
    [HttpPost("chat/{documentId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AskQuestion(int documentId, [FromBody] ChatRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return BadRequest("Question cannot be empty.");
        }

        // Pass the raw string and documentId to the Service Layer
        string answer = await _ragService.GetAnswerAsync(request.Question, documentId);

        return Ok(new 
        { 
            question = request.Question,
            answer = answer 
        });
    }
}

public class ChatRequestDto
{
    public string Question { get; set; } = string.Empty;
}
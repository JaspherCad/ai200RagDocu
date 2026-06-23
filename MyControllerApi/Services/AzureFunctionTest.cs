using UglyToad.PdfPig;

using Azure.Storage.Blobs;
using MyControllerApi.Data;
using MyControllerApi.Models;

using Pgvector;


namespace MyControllerApi.Services;

public interface IAzureFunctionTest
{
    Task<int> ProcessAndIngestPdfAsync(Stream pdfStream, string fileName); //void return as it just saves Vector to db
}

public class AzureFunctionTest : IAzureFunctionTest
{

    private readonly AppDbContext _dbContext;
    /*
        SINCE THIS IS TESTING PHASE: we are not going to store the PDF in Azure Blob Storage yet.

        idea:
        1. Extract text from the PDF using PdfPig
        2. Split the text into smaller chunks (ai suggests 800 characters with 200 character overlap)
        3: vectorize each chunk USING OpenAI service EMBEDDING CLIENT
        4: and save to the database (PostgreSQL) the 



        */
    private readonly IOpenAIVectorService _vectorService;

    public AzureFunctionTest(AppDbContext dbContext, IOpenAIVectorService vectorService)
    {
        _dbContext = dbContext;
        _vectorService = vectorService;
    }

    public async Task<int> ProcessAndIngestPdfAsync(Stream pdfStream, string fileName)
    {
        /*
        SINCE THIS IS TESTING PHASE: we are not going to store the PDF in Azure Blob Storage yet.

        idea:
        1. Extract text from the PDF using PdfPig
        2. Split the text into smaller chunks (ai suggests 800 characters with 200 character overlap)
        3: vectorize each chunk USING OpenAI service EMBEDDING CLIENT
        4: and save to the database (PostgreSQL) the 



        */
        //Extract raw text from the PDF

        var document = new Document
        {
            FileName = fileName,
            Status = DocumentStatus.Processing,
            UploadedAt = DateTime.UtcNow
        };

        _dbContext.Documents.Add(document);

        await _dbContext.SaveChangesAsync();

        try
        {
            //Extract and chunk text
            string fullText = ExtractTextFromPdf(pdfStream);
            List<string> chunks = ChunkText(fullText);

            //vectorize and link to the Document
            foreach (string chunkText in chunks)
            {
                if (string.IsNullOrWhiteSpace(chunkText)) continue;

                Vector vector = await _vectorService.TurnStringToVector(chunkText);

                var documentChunk = new DocumentChunk
                {
                    Content = chunkText,
                    Embedding = vector,
                    DocumentId = document.Id 
                };

                _dbContext.DocumentChunks.Add(documentChunk);
            }

            //Mark as completed and save all the chunks
            document.Status = DocumentStatus.Completed;
            await _dbContext.SaveChangesAsync();

            // Return the ID so the controller knows which document was processed
            return document.Id;
        }
        catch (Exception)
        {
            document.Status = DocumentStatus.Failed;
            await _dbContext.SaveChangesAsync();
            throw; 
        }
    }



    public string ExtractTextFromPdf(Stream pdfStream)
    {
        using var memoryStream = new MemoryStream();
        pdfStream.CopyTo(memoryStream);
        memoryStream.Position = 0;

        using var pdf = PdfDocument.Open(memoryStream);
        var textBuilder = new System.Text.StringBuilder();

        foreach (var page in pdf.GetPages())
        {
            textBuilder.AppendLine(page.Text);
        }

        return textBuilder.ToString();
    }

    public List<string> ChunkText(string text, int chunkSize = 800, int overlap = 200)
    {
        var chunks = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return chunks;

        for (int i = 0; i < text.Length; i += (chunkSize - overlap))
        {
            int length = Math.Min(chunkSize, text.Length - i);
            chunks.Add(text.Substring(i, length));
        }

        return chunks;
    }



}
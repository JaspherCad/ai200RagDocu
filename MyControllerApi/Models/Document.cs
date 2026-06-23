using System.ComponentModel.DataAnnotations;

namespace MyControllerApi.Models;

public class Document
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FileName { get; set; } = string.Empty;

    // Crucial for the UI to know when the "Azure Function" is done processing
    public DocumentStatus Status { get; set; } = DocumentStatus.Processing;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Optional: Navigation property. Allows EF Core to easily load all chunks for a document.
    public ICollection<DocumentChunk> Chunks { get; set; } = new List<DocumentChunk>();
}

public enum DocumentStatus
{
    Processing,
    Completed,
    Failed
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace MyControllerApi.Models;

public class DocumentChunk
{
    [Key]
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public int DocumentId { get; set; }
    public Document Document { get; set; } = null!;


    [Column(TypeName = "vector(1536)")]
    public Vector? Embedding { get; set; }
}
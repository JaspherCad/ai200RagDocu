using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Pgvector;

namespace MyControllerApi.Models;

public class DocumentChunk
{
    [Key]
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public Vector? Embedding { get; set; }
}
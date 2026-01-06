using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaDK.DTOs;

public class CreateBook
{
    public int Id { get; set; }

    [MaxLength(255)]
    public string Title { get; set; } = string.Empty;

    public int Year { get; set; }

    [JsonPropertyName("authorId")]
    public int AuthorId { get; set; }
}



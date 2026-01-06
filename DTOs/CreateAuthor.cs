using System.ComponentModel.DataAnnotations;

namespace BibliotekaDK.DTOs;

public class CreateAuthor
{
    public int Id { get; set; }

    [MaxLength(255)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(255)]
    public string LastName { get; set; } = string.Empty;
}



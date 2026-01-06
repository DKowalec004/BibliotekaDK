using BibliotekaDK.Models;

namespace BibliotekaDK.DTOs;

public class ShowAuthor
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    public ShowAuthor() {}
    public ShowAuthor(Authors author)
    {
        Id = author.Id;
        FirstName = author.FirstName;
        LastName = author.LastName;
    }
}



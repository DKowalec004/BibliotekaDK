using BibliotekaDK.Models;

namespace BibliotekaDK.DTOs;

public class ShowCopy
{
    public int Id { get; set; }
    public int BookId { get; set; }

    public ShowCopy() {}
    public ShowCopy(Copy copy)
    {
        Id = copy.Id;
        BookId = copy.BookId;
    }
}



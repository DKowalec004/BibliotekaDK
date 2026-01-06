using BibliotekaDK.Models;

namespace BibliotekaDK.DTOs;

public class ShowBook
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public ShowAuthor Author { get; set; } = new();

    public ShowBook() {}
    public ShowBook(Books book)
    {
        Id = book.Id;
        Title = book.Title;
        Year = book.Year;
        if (book.Author != null)
        {
            Author = new ShowAuthor(book.Author);
        }
    }
}



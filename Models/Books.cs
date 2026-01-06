namespace BibliotekaDK.Models;

public class Books
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }
    public int AuthorId { get; set; }
    public virtual Authors? Author { get; set; }
    public ICollection<Copy> Copies { get; set; } = new List<Copy>();
}


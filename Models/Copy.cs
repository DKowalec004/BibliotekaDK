namespace BibliotekaDK.Models;

public class Copy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public virtual Books? Book { get; set; }
}


namespace BibliotekaDK.Models;

public class Authors
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public ICollection<Books> Books { get; set; } = new List<Books>();
}


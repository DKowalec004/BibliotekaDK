using Microsoft.EntityFrameworkCore;
using BibliotekaDK.Models;

namespace BibliotekaDK.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Authors> Authors { get; set; }
    public DbSet<Books> Books { get; set; }
    public DbSet<Copy> Copies { get; set; }
 
}


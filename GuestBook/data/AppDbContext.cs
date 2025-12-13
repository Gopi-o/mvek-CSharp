using GuestBook.Models;
using Microsoft.EntityFrameworkCore;



namespace GuestBook.data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        
    }
    
    public DbSet<Review>  Reviews { get; set; }
}
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {}

    public DbSet<User> Users { get; set; }
   
    
}
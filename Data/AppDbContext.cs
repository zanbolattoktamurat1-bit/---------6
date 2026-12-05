using Microsoft.EntityFrameworkCore;
using тапсырма_6.Models;

namespace тапсырма_6.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>()
            .HasIndex(student => student.Email)
            .IsUnique();
    }
}

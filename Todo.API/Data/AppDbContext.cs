using Microsoft.EntityFrameworkCore;
using Todo.API.Models;
namespace Todo.API.Data;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
         public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<TodoItem> TodoItems { get; set; }
      protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Email must be unique
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Column limits
        modelBuilder.Entity<TodoItem>()
            .Property(t => t.Title)
            .HasMaxLength(200);

        // Seed default categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work" },
            new Category { Id = 2, Name = "Personal" },
            new Category { Id = 3, Name = "Shopping" }
        );
    }
    }

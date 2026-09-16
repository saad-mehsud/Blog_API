using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

public class Category
{
    public string CategoryName { get; set; }
    
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
    }
}
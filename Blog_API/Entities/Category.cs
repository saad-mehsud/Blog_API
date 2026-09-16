using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

[PrimaryKey(nameof(CategoryId))]
public class Category
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; }
    public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    public Guid BlogId { get; set; }
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
        
    }
}
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

public class Blog
{
    public Guid BlogId { get; set; }
    public string BlogName { get; set; }
    public string Category { get; set; }
    public DateTime PublishDate { get; set; }
    public int CommentCount { get; set; } = 0;
    public string ContentPath { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public Guid userid { get; set; }
    public Category? category { get; set; }
    public Guid? CategoryId { get; set; }
    public User user { get; set; }
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Configures 1-to-M relationship between Blog and User
        //A user can have many blogs, but a blog can only belong to one user
        modelBuilder.Entity<Blog>()
            .HasOne(b => b.user)
            .WithMany(u => u.Blogs)
            .HasForeignKey(b => b.userid)
            .OnDelete(DeleteBehavior.Cascade);
        //Configures 1-to-M relationship between Blog and Category
        //A category can have many blogs, but a blog can only belong to one category
        modelBuilder.Entity<Blog>()
            .HasOne(b => b.category)
            .WithMany(c => c.Blogs)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);
    }
    
}
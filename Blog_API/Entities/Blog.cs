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
    public User user { get; set; }
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Blog>()
            .HasOne(b => b.user)
            .WithMany(u => u.Blogs)
            .HasForeignKey(b => b.userid)
            .OnDelete(DeleteBehavior.Cascade);
        
    }
    
}
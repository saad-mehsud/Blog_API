using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

public class Comment
{
    public Guid CommentId { get; set; }
    public string CommentText { get; set; }
    public DateTime CommentDate { get; set; }
    public Guid BlogId { get; set; }
    public Blog Blog { get; set; }
    
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Configures 1-to-M relationship between Comment and Blog
        //A comment can only belong to one blog, but a blog can have many comments
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Blog)
            .WithMany(b => b.Comments)
            .HasForeignKey(c => c.BlogId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
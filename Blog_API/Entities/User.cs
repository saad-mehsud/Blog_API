using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;
[PrimaryKey(nameof(userId))]
public class User
{
    public Guid userId { get; set; }
    public string fName { get; set; }
    public string lName { get; set; }
    public string email { get; set; }
    public string passwordHash { get; set; }
    public RefreshToken refreshToken { get; set; }
    public ICollection<Blog> Blogs { get; set; } = new List<Blog>();
    public DateTime createdDate { get; set; }
    public string role { get; set; } = "user";
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.email)
            .IsUnique();
        
    }
}
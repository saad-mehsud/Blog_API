using Microsoft.EntityFrameworkCore;
using Blog_API.Entities;
namespace Blog_API.Data;

public class DbConfig : DbContext
{
    private readonly IConfiguration _configuration;
    
    public DbConfig(DbContextOptions<DbConfig> options, IConfiguration configuration): base(options)
    {
        _configuration = configuration;
    }
    public DbSet<Blog> blogs { get; set; }
    public DbSet<User> users { get; set; }
    public DbSet<RefreshToken> refreshTokens { get; set; }
    public DbSet<ReuseToken> reuseTokens { get; set; }
    public DbSet<Comment> comments { get; set; }
    public DbSet<Category> categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        Blog.OnModelCreating(modelBuilder);
        User.OnModelCreating(modelBuilder);
        RefreshToken.OnModelCreating(modelBuilder);
        ReuseToken.OnModelCreating(modelBuilder);
        Comment.OnModelCreating(modelBuilder);
        Category.OnModelCreating(modelBuilder);
    }
}
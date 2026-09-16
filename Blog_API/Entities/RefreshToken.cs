using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

public enum RefreshTokenStatus
{
    Active,
    Revoked,
    Expired
}
[PrimaryKey(nameof(refreshTokenId))]
public class RefreshToken
{
    public Guid refreshTokenId { get; set; }
    public string refreshToken { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime ExpirationDate { get; set; }
    public RefreshTokenStatus status { get; set; }
    public User User { get; set; }
    public Guid UserId { get; set; }
    public ReuseToken ReuseToken { get; set; }
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Configures a Unique index on the RefreshToken table
        modelBuilder.Entity<RefreshToken>().HasIndex(r => r.refreshToken).IsUnique();
        //Configures 1-to-1 relationship between RefreshToken and User
        //A user can only have one refresh token,and also a refresh token can only belong to one user
        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithOne(u => u.refreshToken)
            .HasForeignKey<RefreshToken>(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        //Configures a conversion to string for the status property
        //This is done to apply a constraint so that
        //the status property can only have the values Active, Revoked, and Expired
        modelBuilder.Entity<RefreshToken>()
            .Property(rt => rt.status)
            .HasMaxLength(20)
            .HasConversion<string>();
    }
}
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Entities;

public enum TokenReuseResult
{
    Allowed,
    Denied,
    Expired
}
[PrimaryKey(nameof(ReuseTokenId))]
public class ReuseToken
{
    public Guid ReuseTokenId { get; set; }
    public Guid TokenId { get; set; }
    public RefreshToken Token { get; set; }
    public DateTime ReuseDate { get; set; }
    public string UserIP { get; set; }
    public TokenReuseResult ReuseResult { get; set; }
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Configures 1-to-1 relationship between ReuseToken and RefreshToken
        //A refresh token can only have one reuse and vice versa
        modelBuilder.Entity<ReuseToken>()
            .HasOne(rt => rt.Token)
            .WithOne(t => t.ReuseToken)
            .HasForeignKey<ReuseToken>(rt => rt.TokenId)
            .OnDelete(DeleteBehavior.Cascade);
        //Configures a conversion to string for the ReuseResult property
        //This is done to apply a constraint so that
        //the ReuseResult property can have values defined in the TokenReuseResult enum
        modelBuilder.Entity<ReuseToken>()
            .Property(rt => rt.ReuseResult)
            .HasMaxLength(20)
            .HasConversion<string>();
    }
}
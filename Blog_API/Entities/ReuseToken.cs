namespace Blog_API.Entities;

public class ReuseToken
{
    public Guid TokenId { get; set; }
    public Guid UserId { get; set; }
    public DateTime ReuseDate { get; set; }
    public string UserIP { get; set; }
}
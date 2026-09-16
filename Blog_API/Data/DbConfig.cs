using Microsoft.EntityFrameworkCore;

namespace Blog_API.Data;

public class DbConfig : DbContext
{
    private readonly IConfiguration _configuration;
    
    public DbConfig(DbContextOptions<DbConfig> options, IConfiguration configuration): base(options)
    {
        _configuration = configuration;
    }
}
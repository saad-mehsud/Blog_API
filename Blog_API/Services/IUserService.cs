using Blog_API.DTOs;
using Blog_API.Entities;

namespace Blog_API.Services;

public interface IUserService
{
    public Task<User> RegisterUserAsync(RegisterUserDTO user);
    public Task<List<User>> GetAllUsersAsync();
    public Task<User> GetUserByEmailAsync(string email);
    public Task<bool> DeleteUserAsync(Guid userId);
    public Task<bool> UpdateUserAsync(Guid userId, User user);
    
}
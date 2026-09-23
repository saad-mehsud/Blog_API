using Blog_API.DTOs;
using Blog_API.Entities;

namespace Blog_API.Services;

public interface IUserService
{
    public Task<User> RegisterUserAsync(RegisterUserDTO user);
    public Task<List<User>> GetAllUsersAsync();
}
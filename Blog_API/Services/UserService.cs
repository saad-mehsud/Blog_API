using Blog_API.DTOs;
using Blog_API.Entities;
using Blog_API.Exceptions;
using Blog_API.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Blog_API.Services;

public class UserService(DbConfig context) : IUserService
{
    public async Task<User> RegisterUserAsync(RegisterUserDTO request)
    {
        if (await context.users.AnyAsync(u => u.email == request.email))
        {
            throw new ConflictException("A user with this email already exists.");
        }

        User user = new()
        {
            email = request.email,
            fName = request.fName,
            lName = request.lName,
            createdDate = request.createdDate
            
        };
        user.passwordHash = new PasswordHasher<User>().HashPassword(user, request.password);
        context.users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await context.users.ToListAsync();
    }

    public async Task<User> GetUserByEmailAsync(string email)
    {
        User user = await context.users.FirstOrDefaultAsync(u => u.email == email);
        if (user is null)
        {
            throw new NotFoundException("User not found");
        }
        else
        {
            return user;
        }
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        User user = await context.users.FindAsync(userId);
        if (user is null)
        {
            throw new NotFoundException("User not found");
            
        }
        else
        {
            context.users.Remove(user);
            bool rowsChanged = await context.SaveChangesAsync()>0;
            return rowsChanged;
        }
    }

    public async Task<bool> UpdateUserAsync(Guid userId, User user)
    {
        if (!(await context.users.AnyAsync(u => u.userId == userId)))
        {
            throw new NotFoundException("User not found");
        }
        else
        {
            context.Update(user);
            bool rowsChanged = await context.SaveChangesAsync()>0;
            return rowsChanged;
        }
    }
}
using Blog_API.Data;
using Blog_API.DTOs;
using Blog_API.Entities;
using Microsoft.AspNetCore.Mvc;
using Blog_API.Exceptions;
using Blog_API.Services;

namespace Blog_API.Controllers;
[Route("/[controller]")]
[ApiController]
public class UserController(IUserService service) : ControllerBase
{
    // GET
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>>  getAllUsersAsync()
    {
        List<User> users = await service.GetAllUsersAsync();
        if (users.Count == 0)
        {
            throw new NotFoundException("No users found");
        }
        return Ok(users);
        
    }
    
    //POST method to create a user 
    [HttpPost("/register")]
    public async Task<ActionResult> registerNewUserAsync(RegisterUserDTO request)
    {
        User user = await service.RegisterUserAsync(request);
        if (user == null)
        {
            throw new BadRequestException("User could not be created");
        }
        else
        {
            return Created();
        }
    }
}
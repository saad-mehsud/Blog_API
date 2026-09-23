using System.ComponentModel.DataAnnotations;

namespace Blog_API.DTOs;

public class RegisterUserDTO
{
    [Required]
    public string fName { get; set; }
    [Required]
    public string lName { get; set; }
    [Required]
    public string email { get; set; }
    [Required]
    public string password { get; set; }
    [Required]
    public DateTime createdDate { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace pratin_backend.Modules.Users.UseCases.CreateUser;

public record CreateUserCommand(
    [Required] string Name, 
    [Required] [EmailAddress] string Email, 
    [Required] [MinLength(8)] string Password
);
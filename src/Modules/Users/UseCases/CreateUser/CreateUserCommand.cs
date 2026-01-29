namespace pratin_backend.Modules.Users.UseCases.CreateUser;

public record CreateUserCommand(string Name, string Email, string Password);
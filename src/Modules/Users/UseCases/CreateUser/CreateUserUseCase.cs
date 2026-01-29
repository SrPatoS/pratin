using pratin_backend.Helpers;

namespace pratin_backend.Modules.Users.UseCases.CreateUser;

public class CreateUserUseCase(IUsersRepository usersRepository)
{
    private readonly IUsersRepository _usersRepository = usersRepository;

    public async Task<CreateUserResult> Execute(CreateUserCommand command)
    {
        var existingUser = await _usersRepository.GetByEmailAsync(command.Email);
        if (existingUser != null)
        {
            throw new Exception("User with this email already exists.");
        }

        var user = new User
        {
            Name = command.Name,
            Email = command.Email,
            PasswordHash = HashPasswordHelper.HashPassword(command.Password)
        };

        await _usersRepository.AddAsync(user);

        return new CreateUserResult(user.Id, user.Name, user.Email);
    }
}
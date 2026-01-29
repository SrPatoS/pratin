namespace pratin_backend.Modules.Users;

public interface IUsersRepository
{
    Task AddAsync(User user);
    Task<User?> GetByEmailAsync(string email);
}
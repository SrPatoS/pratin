using Microsoft.EntityFrameworkCore;
using pratin_backend.Shared.Infrastructure.Database;

namespace pratin_backend.Modules.Users;

public class UsersRepository(AppDbContext context) : IUsersRepository
{
    private readonly AppDbContext _context = context;

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }
}
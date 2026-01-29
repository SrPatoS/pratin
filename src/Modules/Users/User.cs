using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace pratin_backend.Modules.Users;

public class User
{
    public Guid Id { get; init; } = Guid.NewGuid();
    [MaxLength(100)] public string Name { get; init; } = string.Empty;
    [MaxLength(150)] [EmailAddress] public string Email { get; init; } = string.Empty;
    [MaxLength(255)] public string PasswordHash { get; init; } = string.Empty;
}
using System.ComponentModel.DataAnnotations;

namespace pratin_backend.Modules.Brands;

public class Brand
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid UserId { get; init; }
    [MaxLength(100)] public string Name { get; init; } = string.Empty;
    [MaxLength(255)] public string LogoUrl { get; init; } = string.Empty;
    [MaxLength(500)] public string Description { get; init; } = string.Empty;
}

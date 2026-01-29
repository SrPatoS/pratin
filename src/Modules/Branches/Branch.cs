using System.ComponentModel.DataAnnotations;

namespace pratin_backend.Modules.Branches;

public class Branch
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid BrandId { get; init; }
    [MaxLength(100)] public string Name { get; init; } = string.Empty;
    [MaxLength(500)] public string Description { get; init; } = string.Empty;
    [MaxLength(255)] public string ImageUrl { get; init; } = string.Empty;
    [MaxLength(255)] public string? WebsiteUrl { get; init; } = string.Empty;
    [MaxLength(10)] public string DefaultColor { get; init; } = string.Empty;

    // Address Details
    [MaxLength(200)] public string Street { get; init; } = string.Empty;
    [MaxLength(20)] public string Number { get; init; } = string.Empty;
    [MaxLength(100)] public string Neighborhood { get; init; } = string.Empty;
    [MaxLength(100)] public string City { get; init; } = string.Empty;
    [MaxLength(50)] public string State { get; init; } = string.Empty;
    [MaxLength(20)] public string ZipCode { get; init; } = string.Empty;
    [MaxLength(100)] public string? Complement { get; init; }
}
using Microsoft.EntityFrameworkCore;
using pratin_backend.Modules.Users;
using pratin_backend.Modules.Brands;
using pratin_backend.Modules.Branches;

namespace pratin_backend.Shared.Infrastructure.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Branch> Branches { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired();
            entity.Property(e => e.Email).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne<User>().WithOne().HasForeignKey<Brand>(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Name).IsRequired();
        });

        modelBuilder.Entity<Branch>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne<Brand>().WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.Name).IsRequired();
        });
        
        base.OnModelCreating(modelBuilder);
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using espasyo.API.Entities;

namespace espasyo.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Precinct> Precincts { get; set; } = null!;
    public DbSet<Street> Streets { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure Precinct entity
        builder.Entity<Precinct>(entity =>
        {
            entity.ToTable("Precinct");

            entity.HasKey(p => p.Code);

            entity.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(p => p.Name).HasDatabaseName("IX_Precinct_Name");
        });

        // Configure Street entity
        builder.Entity<Street>(entity =>
        {
            entity.ToTable("Street");

            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(s => s.PrecinctCode)
                .IsRequired()
                .HasMaxLength(10);

            entity.HasIndex(s => s.Name).HasDatabaseName("IX_Street_Name");
            entity.HasIndex(s => s.PrecinctCode).HasDatabaseName("IX_Street_PrecinctCode");

            entity.HasOne(s => s.Precinct)
                .WithMany()
                .HasForeignKey(s => s.PrecinctCode)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

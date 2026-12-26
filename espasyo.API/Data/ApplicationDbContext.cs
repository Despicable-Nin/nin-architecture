using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using espasyo.API.Entities;

namespace espasyo.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Precinct> Precincts { get; set; } = null!;
    public DbSet<Street> Streets { get; set; } = null!;
    public DbSet<Entities.AnalysisRun> AnalysisRuns { get; set; } = null!;
    public DbSet<Entities.UserForecastPreference> UserForecastPreferences { get; set; } = null!;
    public DbSet<Entities.Incident> Incidents { get; set; } = null!;
    public DbSet<Entities.ForecastRun> ForecastRuns { get; set; } = null!;
    public DbSet<Entities.ForecastResult> ForecastResults { get; set; } = null!;
    public DbSet<Entities.SpatialForecastResult> SpatialForecastResults { get; set; } = null!;
    public DbSet<Entities.SeasonalDecompositionResult> SeasonalDecompositionResults { get; set; } = null!;
    public DbSet<Entities.Manpower> Manpowers { get; set; } = null!;
    public DbSet<Entities.PrecinctMetadata> PrecinctMetadatas { get; set; } = null!;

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

        // Configure AnalysisRun entity
        builder.Entity<Entities.AnalysisRun>(entity =>
        {
            entity.ToTable("AnalysisRun");

            entity.HasKey(a => a.Id);

            entity.Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(a => a.ParametersJson).IsRequired();
            entity.Property(a => a.ClusterGroupsJson).IsRequired();
            entity.Property(a => a.QualityMetricsJson).IsRequired();
            entity.Property(a => a.CreatedById).IsRequired().HasMaxLength(450);
            entity.Property(a => a.CreatedAt).IsRequired();

            entity.HasIndex(a => a.CreatedAt).HasDatabaseName("IX_AnalysisRun_CreatedAt");
        });

        // Configure UserForecastPreference entity
        builder.Entity<Entities.UserForecastPreference>(entity =>
        {
            entity.ToTable("UserForecastPreference");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(p => p.UserId).IsRequired().HasMaxLength(450);
            entity.Property(p => p.DefaultHorizon).IsRequired();
            entity.Property(p => p.DefaultConfidenceLevel).IsRequired();
            entity.Property(p => p.DefaultModelType).IsRequired();

            entity.HasIndex(p => p.UserId).IsUnique().HasDatabaseName("IX_UserForecastPreference_UserId");
        });

        // Configure Incident entity
        builder.Entity<Entities.Incident>(entity =>
        {
            entity.ToTable("Incident");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(i => i.CaseId).HasMaxLength(100);
            entity.Property(i => i.Address).HasMaxLength(500);
            entity.Property(i => i.SanitizedAddress).HasMaxLength(500);
            entity.Property(i => i.Severity).IsRequired().HasMaxLength(50);
            entity.Property(i => i.CrimeType).IsRequired().HasMaxLength(100);
            entity.Property(i => i.Motive).IsRequired().HasMaxLength(100);
            entity.Property(i => i.PrecinctId).IsRequired();
            entity.Property(i => i.AdditionalInformation).HasMaxLength(2000);
            entity.Property(i => i.Weather).IsRequired().HasMaxLength(50);
            entity.Property(i => i.TimeStamp).IsRequired();

            entity.HasIndex(i => i.TimeStamp).HasDatabaseName("IX_Incident_TimeStamp");

            // FK to Precinct removed: Incident.PrecinctId (Guid) is incompatible with Precinct.Code (string PK)
            // entity.HasOne(i => i.Precinct)
            //     .WithMany()
            //     .HasForeignKey(i => i.PrecinctId)
            //     .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure ForecastRun entity
        builder.Entity<Entities.ForecastRun>(entity =>
        {
            entity.ToTable("ForecastRun");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(f => f.PrecinctId).IsRequired();
            entity.Property(f => f.PrecinctName).IsRequired().HasMaxLength(100);
            entity.Property(f => f.RunAt).IsRequired();
            entity.Property(f => f.Horizon).IsRequired();
            entity.Property(f => f.ConfidenceLevel).IsRequired();
            entity.Property(f => f.ModelType).IsRequired().HasMaxLength(50);
            entity.Property(f => f.RequestedModelType).HasMaxLength(50);
            entity.Property(f => f.EffectiveModelType).HasMaxLength(50);
            entity.Property(f => f.ModelFallbackReason).HasMaxLength(500);
            entity.Property(f => f.HistoricalDataJson).HasMaxLength(10000);
            entity.Property(f => f.Status).IsRequired().HasMaxLength(20);
            entity.Property(f => f.GeneratedById).IsRequired().HasMaxLength(450);
            entity.Property(f => f.Name).HasMaxLength(200);

            entity.HasIndex(f => f.RunAt).HasDatabaseName("IX_ForecastRun_RunAt");
        });

        // Configure ForecastResult entity
        builder.Entity<Entities.ForecastResult>(entity =>
        {
            entity.ToTable("ForecastResult");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(f => f.ForecastRunId).IsRequired();
            entity.Property(f => f.PrecinctName).IsRequired().HasMaxLength(100);
            entity.Property(f => f.CrimeType).IsRequired().HasMaxLength(100);
            entity.Property(f => f.RiskLevel).IsRequired().HasMaxLength(20);
            entity.Property(f => f.Trend).IsRequired().HasMaxLength(20);
            entity.Property(f => f.Shift).HasMaxLength(50);

            entity.HasIndex(f => f.ForecastRunId).HasDatabaseName("IX_ForecastResult_ForecastRunId");

            entity.HasOne(f => f.ForecastRun)
                .WithMany(f => f.ForecastResults)
                .HasForeignKey(f => f.ForecastRunId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure SpatialForecastResult entity
        builder.Entity<Entities.SpatialForecastResult>(entity =>
        {
            entity.ToTable("SpatialForecastResult");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(f => f.ForecastRunId).IsRequired();
            entity.Property(f => f.PrecinctName).IsRequired().HasMaxLength(100);
            entity.Property(f => f.RiskLevel).IsRequired().HasMaxLength(20);
            entity.Property(f => f.Trend).IsRequired().HasMaxLength(20);

            entity.HasIndex(f => f.ForecastRunId).HasDatabaseName("IX_SpatialForecastResult_ForecastRunId");

            entity.HasOne(f => f.ForecastRun)
                .WithMany(f => f.SpatialResults)
                .HasForeignKey(f => f.ForecastRunId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure SeasonalDecompositionResult entity
        builder.Entity<Entities.SeasonalDecompositionResult>(entity =>
        {
            entity.ToTable("SeasonalDecompositionResult");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(f => f.ForecastRunId).IsRequired();
            entity.Property(f => f.PrecinctName).IsRequired().HasMaxLength(100);
            entity.Property(f => f.CrimeType).IsRequired().HasMaxLength(100);
            entity.Property(f => f.TrendData).HasMaxLength(5000);
            entity.Property(f => f.SeasonalData).HasMaxLength(5000);
            entity.Property(f => f.ResidualData).HasMaxLength(5000);

            entity.HasIndex(f => f.ForecastRunId).HasDatabaseName("IX_SeasonalDecompositionResult_ForecastRunId");

            entity.HasOne(f => f.ForecastRun)
                .WithMany(f => f.SeasonalResults)
                .HasForeignKey(f => f.ForecastRunId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Manpower entity
        builder.Entity<Entities.Manpower>(entity =>
        {
            entity.ToTable("Manpower");

            entity.HasKey(m => m.Id);

            entity.Property(m => m.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(m => m.PrecinctId).IsRequired();
            entity.Property(m => m.Shift).IsRequired();
            entity.Property(m => m.HeadCount).IsRequired();
            entity.Property(m => m.Status).IsRequired().HasMaxLength(20);
            entity.Property(m => m.LastUpdated).IsRequired();

            entity.HasIndex(m => m.PrecinctId).HasDatabaseName("IX_Manpower_PrecinctId");
        });

        // Configure PrecinctMetadata entity
        builder.Entity<Entities.PrecinctMetadata>(entity =>
        {
            entity.ToTable("PrecinctMetadata");

            entity.HasKey(p => p.Code);

            entity.Property(p => p.Code).IsRequired().HasMaxLength(10);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Population);
            entity.Property(p => p.AreaKm2).HasPrecision(10, 4);
            entity.Property(p => p.Latitude).HasPrecision(10, 7);
            entity.Property(p => p.Longitude).HasPrecision(10, 7);
            entity.Property(p => p.Description).HasMaxLength(2000);
            entity.Property(p => p.ContactInfo).HasMaxLength(500);
        });
    }
}

using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;

namespace IntelligenceAnalytics.Data
{
    public class ApplicationDbContextAppSettings : DbContext
    {
        public ApplicationDbContextAppSettings(DbContextOptions<ApplicationDbContextAppSettings> options)
            : base(options)
        {
        }

        public DbSet<AppSettingsDefinition> AppSettingsDefinitions { get; set; } = null!;
        public DbSet<AppSettingsValue> AppSettingsValues { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set the default schema for this context
            modelBuilder.HasDefaultSchema("appsettings");

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AppSettingsDefinition>(entity =>
            {
                entity.ToTable("AppSettingsDefinitions", schema: "appsettings");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.Section).HasColumnName("Section").IsRequired().HasMaxLength(100);
                entity.Property(e => e.SettingKey).HasColumnName("SettingKey").IsRequired().HasMaxLength(100);
                entity.Property(e => e.Label).HasColumnName("Label").IsRequired().HasMaxLength(255);
                entity.Property(e => e.ControlType).HasColumnName("ControlType").IsRequired().HasMaxLength(50);
                entity.Property(e => e.Options).HasColumnName("Options");
                entity.Property(e => e.DefaultValue).HasColumnName("DefaultValue");
                entity.Property(e => e.IsRequired).HasColumnName("IsRequired");
                entity.Property(e => e.Order).HasColumnName("Order");
                entity.Property(e => e.HelperText).HasColumnName("HelperText").HasMaxLength(500);

                // Composite unique index: Section + SettingKey
                entity.HasIndex(e => new { e.Section, e.SettingKey })
                      .IsUnique()
                      .HasDatabaseName("UQ_AppSettingsDefinition_Section_Key");
            });

            modelBuilder.Entity<AppSettingsValue>(entity =>
            {
                entity.ToTable("AppSettingsValues", schema: "appsettings");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.UserId).HasColumnName("UserId").IsRequired();
                entity.Property(e => e.SettingKey).HasColumnName("SettingKey").IsRequired().HasMaxLength(100);
                
                // Explicitly mapping to jsonb for PostgreSQL
                entity.Property(e => e.ValueJson)
                      .HasColumnName("ValueJson")
                      .HasColumnType("jsonb");

                entity.Property(e => e.LastUpdated)
                      .HasColumnName("LastUpdated")
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Unique index per user + setting key
                entity.HasIndex(e => new { e.UserId, e.SettingKey })
                      .IsUnique()
                      .HasDatabaseName("UQ_AppSettingsValue_User_Key");
            });
        }
    }
}
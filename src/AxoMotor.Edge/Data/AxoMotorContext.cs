using AxoMotor.Edge.Data.Enums;
using AxoMotor.Edge.Helpers;
using Microsoft.EntityFrameworkCore;

namespace AxoMotor.Edge.Data;

public class AxoMotorContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Device> Devices { get; set; }

    public DbSet<Trip> Trips { get; set; }

    public DbSet<SensorTelemetry> SensorTelemetries { get; set; }

    public DbSet<Position> Positions { get; set; }

    public DbSet<DeviceEvent> Events { get; set; }

    public DbSet<VideoRecording> VideoRecordings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.ToTable("Devices")
                .HasKey(e => e.DeviceId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.DeviceId);
            entity.HasIndex(e => e.SerialNumber);

            entity.Property(e => e.SerialNumber)
                .HasMaxLength(12);
            entity.Property(e => e.Tag)
                .HasMaxLength(16);

            entity.Property(e => e.Type)
                .HasConversion<string>()
                .HasColumnType(AxoMotorExtensions.GetMySqlEnumString<DeviceType>());
            entity.Property(e => e.BatteryLevel);
            entity.Property(e => e.IsActive)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(false);
            entity.Property(e => e.IsEnabled)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(true);
            entity.Property(e => e.RegisteredAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("NULL ON UPDATE CURRENT_TIMESTAMP")
                .ValueGeneratedOnUpdate();

            entity.HasMany(d => d.Events)
                .WithOne(p => p.Device)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(d => d.SensorTelemetries)
                .WithOne(p => p.Device)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(d => d.VideoRecordings)
                .WithOne(p => p.Device)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.ToTable("Trips")
                .HasKey(e => e.TripUId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.DriverUId);

            entity.Property(e => e.Status)
                .HasConversion<string>()
                .HasColumnType(AxoMotorExtensions.GetMySqlEnumString<TripStatus>());
            entity.Property(e => e.CreatedAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
            entity.Property(e => e.StartedAt)
                .HasColumnType("timestamp");
            entity.Property(e => e.FinishedAt)
                .HasColumnType("timestamp");

            entity.HasMany(d => d.VideoRecordings)
                .WithOne(p => p.Trip)
                .HasForeignKey(e => e.TripUId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(d => d.Positions)
                .WithOne(p => p.Trip)
                .HasForeignKey(e => e.TripUId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(d => d.Events)
                .WithOne(p => p.Trip)
                .HasForeignKey(e => e.TripUId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<SensorTelemetry>(entity =>
        {
            entity.ToTable("SensorTelemetries")
                .HasKey(e => e.RecordId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.DeviceId);

            entity.Property(e => e.AccelX)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.AccelY)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.AccelZ)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.AccelTotal)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.AccelLong)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.AccelLat)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.YawRate)
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.Jerk)
                .HasColumnType("decimal(10, 5)");

            entity.Property(e => e.RegisteredAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("Positions")
                .HasKey(e => e.PositionId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.TripUId);

            entity.Property(e => e.Latitude)
                .HasColumnType("decimal(10, 6)");
            entity.Property(e => e.Longitude)
                .HasColumnType("decimal(10, 6)");
            entity.Property(e => e.Speed)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.WasCopied)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(false);

            entity.Property(e => e.RegisteredAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<DeviceEvent>(entity =>
        {
            entity.ToTable("DeviceEvents")
                .HasKey(e => e.EventId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.DeviceId);
            entity.HasIndex(e => e.TripUId);
            entity.HasIndex(e => e.PositionId);

            entity.Property(e => e.Code)
                .HasConversion<string>()
                .HasColumnType(AxoMotorExtensions.GetMySqlEnumString<EventCode>());
            entity.Property(e => e.WasCopied)
                .HasColumnType("tinyint(1)")
                .HasDefaultValue(false);

            entity.Property(e => e.RegisteredAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<VideoRecording>(entity =>
        {
            entity.ToTable("VideoRecordings")
                .HasKey(e => e.RecordingId)
                .HasName("PRIMARY");

            entity.HasIndex(e => e.DeviceId);
            entity.HasIndex(e => e.TripUId);

            entity.Property(e => e.FileUrl)
                .HasMaxLength(250);
            entity.Property(e => e.Quality)
                .HasConversion<string>()
                .HasColumnType(AxoMotorExtensions.GetMySqlEnumString<VideoQuality>());
            entity.Property(e => e.TotalDuration)
                .HasColumnType("time");

            entity.Property(e => e.CapturedAt)
                .HasColumnType("timestamp")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .ValueGeneratedOnAdd();
        });
    }
}

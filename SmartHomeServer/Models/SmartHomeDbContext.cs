using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SmartHomeServer.Models;

public partial class SmartHomeDbContext : DbContext
{
    public SmartHomeDbContext()
    {
    }

    public SmartHomeDbContext(DbContextOptions<SmartHomeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actuator> Actuators { get; set; }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<Command> Commands { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<SensorDatum> SensorData { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=HUNGBRUH;Database=SmartHomeDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actuator>(entity =>
        {
            entity.HasKey(e => e.ActuatorId).HasName("PK__Actuator__BE4B1791C0454AAC");

            entity.Property(e => e.ActuatorId).HasColumnName("actuator_id");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Status)
                .HasDefaultValue(false)
                .HasColumnName("status");

            entity.HasOne(d => d.Device).WithMany(p => p.Actuators)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_Actuators_Devices");
        });

        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__Alerts__4B8FB03AFB9BDA20");

            entity.Property(e => e.AlertId).HasColumnName("alert_id");
            entity.Property(e => e.Condition)
                .HasMaxLength(100)
                .HasColumnName("condition");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Value).HasColumnName("value");

            entity.HasOne(d => d.Device).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_Alerts_Devices");
        });

        modelBuilder.Entity<Command>(entity =>
        {
            entity.HasKey(e => e.CommandId).HasName("PK__Commands__F536D5DA07987806");

            entity.Property(e => e.CommandId).HasColumnName("command_id");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasColumnName("action");
            entity.Property(e => e.ActuatorId).HasColumnName("actuator_id");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Actuator).WithMany(p => p.Commands)
                .HasForeignKey(d => d.ActuatorId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Commands_Actuators");

            entity.HasOne(d => d.Device).WithMany(p => p.Commands)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Commands_Devices");

            entity.HasOne(d => d.User).WithMany(p => p.Commands)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Commands_Users");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("PK__Devices__3B085D8BF2FA82A0");

            entity.HasIndex(e => e.UserId, "idx_device_user");

            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DeviceName)
                .HasMaxLength(100)
                .HasColumnName("device_name");
            entity.Property(e => e.Status)
                .HasDefaultValue(true)
                .HasColumnName("status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Devices)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Devices_Users");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Logs__9E2397E0CE72AE54");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.Action)
                .HasMaxLength(255)
                .HasColumnName("action");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Logs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Logs_Users");
        });

        modelBuilder.Entity<SensorDatum>(entity =>
        {
            entity.HasKey(e => e.DataId).HasName("PK__SensorDa__F5A76B3B8354DA61");

            entity.HasIndex(e => e.DeviceId, "idx_sensor_device");

            entity.HasIndex(e => e.Timestamp, "idx_sensor_time");

            entity.Property(e => e.DataId).HasColumnName("data_id");
            entity.Property(e => e.DeviceId).HasColumnName("device_id");
            entity.Property(e => e.Humidity).HasColumnName("humidity");
            entity.Property(e => e.Light).HasColumnName("light");
            entity.Property(e => e.Temperature).HasColumnName("temperature");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("timestamp");

            entity.HasOne(d => d.Device).WithMany(p => p.SensorData)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_SensorData_Devices");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370F490984E6");

            entity.HasIndex(e => e.Email, "UQ__Users__AB6E61644BD67C98").IsUnique();

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC572EB73C664").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(10)
                .HasDefaultValue("USER")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

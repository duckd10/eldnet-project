using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EquipmentBorrowing.Models;

namespace EquipmentBorrowing.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Loan> Loans => Set<Loan>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Equipment>().HasIndex(x => x.AssetTag).IsUnique();
        builder.Entity<Equipment>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<Loan>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<Reservation>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<MaintenanceRecord>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, AssetTag = "CAM-001", Name = "Canon EOS 90D", Category = "Camera", Location = "Media Lab", Condition = "Excellent" },
            new Equipment { Id = 2, AssetTag = "LAP-014", Name = "Dell Latitude 5420", Category = "Laptop", Location = "IT Store", Condition = "Good" },
            new Equipment { Id = 3, AssetTag = "PRO-003", Name = "Epson Projector", Category = "Presentation", Location = "Room 204", Condition = "Good" });
    }
}

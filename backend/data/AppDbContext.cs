using Microsoft.EntityFrameworkCore;

namespace DataApi;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Fix #1: Unique index prevents double-booking the same slot
        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.BranchId, a.SlotStartTime })
            .IsUnique()
            .HasFilter(null);

        modelBuilder.Entity<AdminUser>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}

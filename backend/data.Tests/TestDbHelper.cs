using Microsoft.EntityFrameworkCore;
using DataApi;

namespace Data.Tests;

public static class TestDbHelper
{
    public static AppDbContext CreateContext(string? dbName = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName ?? Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    public static Branch SeedBranch(AppDbContext db, string name = "Test Branch", string city = "Test City")
    {
        var branch = new Branch
        {
            BranchId = Guid.NewGuid(),
            Name = name,
            City = city,
            Address = "1 Test St",
            WorkingHoursStart = new TimeSpan(9, 0, 0),
            WorkingHoursEnd = new TimeSpan(17, 0, 0),
            Timezone = "UTC"
        };
        db.Branches.Add(branch);
        db.SaveChanges();
        return branch;
    }

    public static AdminUser SeedAdmin(AppDbContext db, string username = "admin", string password = "admin123")
    {
        var admin = new AdminUser
        {
            AdminId = Guid.NewGuid(),
            Username = username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Admin"
        };
        db.AdminUsers.Add(admin);
        db.SaveChanges();
        return admin;
    }

    public static Appointment SeedAppointment(AppDbContext db, Guid branchId,
        DateTime slotStart, string status = "Booked")
    {
        var appt = new Appointment
        {
            AppointmentId = Guid.NewGuid(),
            BranchId = branchId,
            CustomerName = "John Doe",
            IDNumber = "1234567890",
            Phone = "0821234567",
            Reason = "Account opening",
            SlotStartTime = slotStart,
            SlotEndTime = slotStart.AddHours(1),
            Status = status,
            CreatedAt = DateTime.UtcNow
        };
        db.Appointments.Add(appt);
        db.SaveChanges();
        return appt;
    }
}

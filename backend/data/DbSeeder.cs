namespace DataApi;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        // Ensure database is created (for SQLite / other providers)
        try { db.Database.EnsureCreated(); } catch { }

        if (!db.Branches.Any())
        {
            db.Branches.Add(new Branch
            {
                BranchId = Guid.NewGuid(),
                Name = "Central Branch",
                City = "Johannesburg",
                Address = "1 Main St",
                WorkingHoursStart = new TimeSpan(9, 0, 0),
                WorkingHoursEnd = new TimeSpan(17, 0, 0),
                Timezone = "UTC"
            });
            db.Branches.Add(new Branch
            {
                BranchId = Guid.NewGuid(),
                Name = "Sandton Branch",
                City = "Sandton",
                Address = "15 Rivonia Rd",
                WorkingHoursStart = new TimeSpan(8, 0, 0),
                WorkingHoursEnd = new TimeSpan(16, 0, 0),
                Timezone = "UTC"
            });
            db.SaveChanges();
        }

        if (!db.AdminUsers.Any())
        {
            db.AdminUsers.Add(new AdminUser
            {
                AdminId = Guid.NewGuid(),
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin"
            });
            db.SaveChanges();
        }
    }
}

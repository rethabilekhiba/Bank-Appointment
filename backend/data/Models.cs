using System.ComponentModel.DataAnnotations;

namespace DataApi;

public class Branch
{
    [Key]
    public Guid BranchId { get; set; }

    [Required, MaxLength(100)]
    public string? Name { get; set; }

    [Required, MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(200)]
    public string? Address { get; set; }

    public TimeSpan WorkingHoursStart { get; set; }
    public TimeSpan WorkingHoursEnd { get; set; }

    [MaxLength(50)]
    public string? Timezone { get; set; }
}

public class Appointment
{
    [Key]
    public Guid AppointmentId { get; set; }
    public Guid BranchId { get; set; }

    [Required, MaxLength(150)]
    public string? CustomerName { get; set; }

    [Required, MaxLength(20)]
    public string? IDNumber { get; set; }

    [Required, MaxLength(500)]
    public string? Reason { get; set; }

    public DateTime SlotStartTime { get; set; }
    public DateTime SlotEndTime { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(20)]
    public string? Status { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class Customer
{
    [Key]
    public Guid CustomerId { get; set; }

    [MaxLength(150)]
    public string? FullName { get; set; }

    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MaxLength(20)]
    public string? IDNumber { get; set; }
}

public class AdminUser
{
    [Key]
    public Guid AdminId { get; set; }

    [Required, MaxLength(50)]
    public string? Username { get; set; }

    [Required]
    public string? PasswordHash { get; set; }

    [MaxLength(20)]
    public string? Role { get; set; }
}

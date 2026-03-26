using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AvailabilityController : ControllerBase
{
    private readonly AppDbContext _db;
    public AvailabilityController(AppDbContext db) => _db = db;

    [HttpGet("{branchId}")]
    public async Task<IActionResult> Get(Guid branchId, [FromQuery] DateTime date)
    {
        var branch = await _db.Branches.FindAsync(branchId);
        if (branch == null) return NotFound();

        var start = date.Date + branch.WorkingHoursStart;
        var end = date.Date + branch.WorkingHoursEnd;

        // Fix #4: Single query instead of N+1 — fetch all booked slot times for this day
        var bookedList = await _db.Appointments
            .Where(a => a.BranchId == branchId
                     && a.SlotStartTime >= start
                     && a.SlotStartTime < end
                     && a.Status != "Resolved" && a.Status != "Cancelled")
            .Select(a => a.SlotStartTime)
            .ToListAsync();
        var bookedSlots = new HashSet<DateTime>(bookedList);

        var slots = new List<object>();
        for (var dt = start; dt < end; dt = dt.AddHours(1))
        {
            slots.Add(new { Start = dt, End = dt.AddHours(1), Available = !bookedSlots.Contains(dt) });
        }

        return Ok(slots);
    }
}

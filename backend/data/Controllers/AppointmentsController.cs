using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    public AppointmentsController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Appointment req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        req.AppointmentId = Guid.NewGuid();
        req.CreatedAt = DateTime.UtcNow;
        req.Status = "Booked";
        _db.Appointments.Add(req);

        try
        {
            // Fix #1: Unique index (BranchId, SlotStartTime) catches concurrent inserts
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new { message = "Slot already booked" });
        }

        return CreatedAtAction(nameof(GetById), new { id = req.AppointmentId }, req);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        return Ok(a);
    }

    // Fix #8: Pagination support via page/pageSize query params
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 200) pageSize = 50;

        var query = _db.Appointments.AsQueryable();
        if (!string.IsNullOrEmpty(status))
            query = query.Where(a => a.Status != status);

        var total = await query.CountAsync();
        var list = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { data = list, total, page, pageSize });
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/approve")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        a.Status = "Approved";
        await _db.SaveChangesAsync();
        return Ok(a);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/resolve")]
    public async Task<IActionResult> Resolve(Guid id)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        a.Status = "Resolved";
        await _db.SaveChangesAsync();
        return Ok(a);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var a = await _db.Appointments.FindAsync(id);
        if (a == null) return NotFound();
        _db.Appointments.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

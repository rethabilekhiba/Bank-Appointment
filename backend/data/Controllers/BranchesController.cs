using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataApi.Controllers;

[ApiController]
[Route("[controller]")]
public class BranchesController : ControllerBase
{
    private readonly AppDbContext _db;
    public BranchesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var branches = await _db.Branches.ToListAsync();
        return Ok(branches);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var b = await _db.Branches.FindAsync(id);
        if (b == null) return NotFound();
        return Ok(b);
    }

    [HttpGet("{id}/working-hours")]
    public async Task<IActionResult> WorkingHours(Guid id)
    {
        var b = await _db.Branches.FindAsync(id);
        if (b == null) return NotFound();
        return Ok(new { b.WorkingHoursStart, b.WorkingHoursEnd, b.Timezone });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Branch branch)
    {
        branch.BranchId = Guid.NewGuid();
        _db.Branches.Add(branch);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = branch.BranchId }, branch);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, [FromBody] Branch update)
    {
        var b = await _db.Branches.FindAsync(id);
        if (b == null) return NotFound();
        b.Name = update.Name;
        b.City = update.City;
        b.Address = update.Address;
        b.WorkingHoursStart = update.WorkingHoursStart;
        b.WorkingHoursEnd = update.WorkingHoursEnd;
        b.Timezone = update.Timezone;
        await _db.SaveChangesAsync();
        return Ok(b);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var b = await _db.Branches.FindAsync(id);
        if (b == null) return NotFound();
        _db.Branches.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

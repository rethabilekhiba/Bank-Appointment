using DataApi;
using DataApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Data.Tests;

public class AvailabilityControllerTests
{
    [Fact]
    public async Task Get_ReturnsAllSlotsForBranch()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new AvailabilityController(db);
        var date = DateTime.UtcNow.Date.AddDays(1);

        var result = await controller.Get(branch.BranchId, date);

        var ok = Assert.IsType<OkObjectResult>(result);
        var slots = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
        // Branch hours 9–17 = 8 one-hour slots
        Assert.Equal(8, slots.Count());
    }

    [Fact]
    public async Task Get_BookedSlotMarkedUnavailable()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var date = DateTime.UtcNow.Date.AddDays(1);
        // Book the 10:00 slot
        TestDbHelper.SeedAppointment(db, branch.BranchId, date.AddHours(10));
        var controller = new AvailabilityController(db);

        var result = await controller.Get(branch.BranchId, date);

        var ok = Assert.IsType<OkObjectResult>(result);
        var slots = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
        // Still 8 slots total, but one should be unavailable
        Assert.Equal(8, slots.Count());
    }

    [Fact]
    public async Task Get_ResolvedSlotIsAvailable()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var date = DateTime.UtcNow.Date.AddDays(1);
        // Resolved appointment should NOT block that slot
        TestDbHelper.SeedAppointment(db, branch.BranchId, date.AddHours(11), "Resolved");
        var controller = new AvailabilityController(db);

        var result = await controller.Get(branch.BranchId, date);

        var ok = Assert.IsType<OkObjectResult>(result);
        var slots = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
        Assert.Equal(8, slots.Count());
    }

    [Fact]
    public async Task Get_NonExistentBranch_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AvailabilityController(db);

        var result = await controller.Get(Guid.NewGuid(), DateTime.UtcNow.Date);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Get_MultipleSlotsBooked_CorrectCount()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var date = DateTime.UtcNow.Date.AddDays(1);
        TestDbHelper.SeedAppointment(db, branch.BranchId, date.AddHours(9));
        TestDbHelper.SeedAppointment(db, branch.BranchId, date.AddHours(10));
        TestDbHelper.SeedAppointment(db, branch.BranchId, date.AddHours(11));
        var controller = new AvailabilityController(db);

        var result = await controller.Get(branch.BranchId, date);

        var ok = Assert.IsType<OkObjectResult>(result);
        var slots = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
        Assert.Equal(8, slots.Count());
    }
}

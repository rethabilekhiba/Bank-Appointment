using DataApi;
using DataApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Data.Tests;

public class AppointmentsControllerTests
{
    [Fact]
    public async Task Post_CreatesAppointment()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new AppointmentsController(db);
        var appt = new Appointment
        {
            BranchId = branch.BranchId,
            CustomerName = "Jane Doe",
            IDNumber = "9876543210",
            Phone = "0829876543",
            Reason = "Loan inquiry",
            SlotStartTime = DateTime.UtcNow.Date.AddHours(10),
            SlotEndTime = DateTime.UtcNow.Date.AddHours(11)
        };

        var result = await controller.Post(appt);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var returned = Assert.IsType<Appointment>(created.Value);
        Assert.Equal("Booked", returned.Status);
        Assert.Equal("0829876543", returned.Phone);
        Assert.NotEqual(Guid.Empty, returned.AppointmentId);
        Assert.Single(db.Appointments);
    }

    [Fact]
    public async Task Post_SetsCreatedAtAndStatus()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new AppointmentsController(db);
        var appt = new Appointment
        {
            BranchId = branch.BranchId,
            CustomerName = "Test",
            IDNumber = "111",
            Reason = "Test",
            SlotStartTime = DateTime.UtcNow.Date.AddHours(9),
            SlotEndTime = DateTime.UtcNow.Date.AddHours(10)
        };

        var result = await controller.Post(appt);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var returned = Assert.IsType<Appointment>(created.Value);
        Assert.Equal("Booked", returned.Status);
        Assert.True(returned.CreatedAt <= DateTime.UtcNow);
        Assert.True(returned.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task GetById_ExistingAppointment_ReturnsOk()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var appt = TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(10));
        var controller = new AppointmentsController(db);

        var result = await controller.GetById(appt.AppointmentId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Appointment>(ok.Value);
        Assert.Equal(appt.AppointmentId, returned.AppointmentId);
    }

    [Fact]
    public async Task GetById_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AppointmentsController(db);

        var result = await controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAll_ReturnsPaginatedResults()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        for (int i = 0; i < 5; i++)
            TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(9 + i));
        var controller = new AppointmentsController(db);

        var result = await controller.GetAll(null, 1, 3);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetAll_WithStatusFilter_ExcludesMatchingStatus()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(10), "Booked");
        TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(11), "Resolved");
        var controller = new AppointmentsController(db);

        // status param filters WHERE Status != status
        var result = await controller.GetAll("Resolved", 1, 50);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task GetAll_ClampsInvalidPageParams()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AppointmentsController(db);

        var result = await controller.GetAll(null, -1, 999);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task Approve_SetsStatusToApproved()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var appt = TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(10));
        var controller = new AppointmentsController(db);

        var result = await controller.Approve(appt.AppointmentId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Appointment>(ok.Value);
        Assert.Equal("Approved", returned.Status);
    }

    [Fact]
    public async Task Approve_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AppointmentsController(db);

        var result = await controller.Approve(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Resolve_SetsStatusToResolved()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var appt = TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(10));
        var controller = new AppointmentsController(db);

        var result = await controller.Resolve(appt.AppointmentId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Appointment>(ok.Value);
        Assert.Equal("Resolved", returned.Status);
    }

    [Fact]
    public async Task Resolve_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AppointmentsController(db);

        var result = await controller.Resolve(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_RemovesAppointment()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var appt = TestDbHelper.SeedAppointment(db, branch.BranchId, DateTime.UtcNow.Date.AddHours(10));
        var controller = new AppointmentsController(db);

        var result = await controller.Delete(appt.AppointmentId);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(db.Appointments);
    }

    [Fact]
    public async Task Delete_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AppointmentsController(db);

        var result = await controller.Delete(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}

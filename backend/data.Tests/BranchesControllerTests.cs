using DataApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using DataApi;
using Xunit;

namespace Data.Tests;

public class BranchesControllerTests
{
    [Fact]
    public async Task Get_ReturnsAllBranches()
    {
        using var db = TestDbHelper.CreateContext();
        TestDbHelper.SeedBranch(db, "Branch A", "City A");
        TestDbHelper.SeedBranch(db, "Branch B", "City B");
        var controller = new BranchesController(db);

        var result = await controller.Get();

        var ok = Assert.IsType<OkObjectResult>(result);
        var branches = Assert.IsAssignableFrom<IEnumerable<Branch>>(ok.Value);
        Assert.Equal(2, branches.Count());
    }

    [Fact]
    public async Task GetById_ExistingBranch_ReturnsOk()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new BranchesController(db);

        var result = await controller.Get(branch.BranchId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Branch>(ok.Value);
        Assert.Equal(branch.BranchId, returned.BranchId);
    }

    [Fact]
    public async Task GetById_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new BranchesController(db);

        var result = await controller.Get(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task WorkingHours_ReturnsHoursForBranch()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new BranchesController(db);

        var result = await controller.WorkingHours(branch.BranchId);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task WorkingHours_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new BranchesController(db);

        var result = await controller.WorkingHours(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Post_CreatesBranch()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new BranchesController(db);
        var branch = new Branch
        {
            Name = "New Branch",
            City = "New City",
            Address = "123 St",
            WorkingHoursStart = new TimeSpan(9, 0, 0),
            WorkingHoursEnd = new TimeSpan(17, 0, 0),
            Timezone = "UTC"
        };

        var result = await controller.Post(branch);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        var returned = Assert.IsType<Branch>(created.Value);
        Assert.Equal("New Branch", returned.Name);
        Assert.NotEqual(Guid.Empty, returned.BranchId);
        Assert.Single(db.Branches);
    }

    [Fact]
    public async Task Put_UpdatesBranch()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new BranchesController(db);
        var update = new Branch
        {
            Name = "Updated",
            City = "Updated City",
            Address = "456 Ave",
            WorkingHoursStart = new TimeSpan(8, 0, 0),
            WorkingHoursEnd = new TimeSpan(16, 0, 0),
            Timezone = "UTC"
        };

        var result = await controller.Put(branch.BranchId, update);

        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<Branch>(ok.Value);
        Assert.Equal("Updated", returned.Name);
        Assert.Equal("Updated City", returned.City);
    }

    [Fact]
    public async Task Put_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new BranchesController(db);

        var result = await controller.Put(Guid.NewGuid(), new Branch());

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_RemovesBranch()
    {
        using var db = TestDbHelper.CreateContext();
        var branch = TestDbHelper.SeedBranch(db);
        var controller = new BranchesController(db);

        var result = await controller.Delete(branch.BranchId);

        Assert.IsType<NoContentResult>(result);
        Assert.Empty(db.Branches);
    }

    [Fact]
    public async Task Delete_NonExistent_ReturnsNotFound()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new BranchesController(db);

        var result = await controller.Delete(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}

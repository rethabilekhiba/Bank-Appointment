using DataApi;
using DataApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Data.Tests;

public class AdminControllerTests
{
    private static IConfiguration CreateConfig()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "BankAppointment-SuperSecret-Key-Min32Chars!",
                ["Jwt:Issuer"] = "BankAppointmentAPI",
                ["Jwt:Audience"] = "BankAppointmentClient"
            })
            .Build();
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        using var db = TestDbHelper.CreateContext();
        TestDbHelper.SeedAdmin(db, "testadmin", "pass123");
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = "testadmin", Password = "pass123" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
        // The response should contain a token property
        var token = ok.Value!.GetType().GetProperty("token")?.GetValue(ok.Value) as string;
        Assert.False(string.IsNullOrEmpty(token));
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        using var db = TestDbHelper.CreateContext();
        TestDbHelper.SeedAdmin(db, "admin", "correct");
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = "admin", Password = "wrong" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_NonExistentUser_ReturnsUnauthorized()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = "noone", Password = "pass" });

        Assert.IsType<UnauthorizedObjectResult>(result);
    }

    [Fact]
    public async Task Login_EmptyUsername_ReturnsBadRequest()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = "", Password = "pass" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_EmptyPassword_ReturnsBadRequest()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = "admin", Password = "" });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Login_NullFields_ReturnsBadRequest()
    {
        using var db = TestDbHelper.CreateContext();
        var controller = new AdminController(db, CreateConfig());

        var result = await controller.Login(new LoginRequest { Username = null, Password = null });

        Assert.IsType<BadRequestObjectResult>(result);
    }
}

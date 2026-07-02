using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Real_Time_Chat_App.Data;
using Real_Time_Chat_App.Controllers;
using Real_Time_Chat_App.Models;

namespace UnitTests.ControllerTests;

public class AuthControllerTest
{
    [Fact]
    public void AuthTestProject_IsConfigured()
    {
        Assert.True(true);
    }

    [Fact]
    public void IsValidEmail_ReturnsTrue_ForValidEmail()
    {
        var controller = new AuthController(null!, new PasswordHasher<Users>());
        var result = controller.IsValidEmail("test@test.com");
        Assert.True(result);
    }

    [Fact]
    public void CreateUser_ReturnsTrue()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        using var context = new AppDbContext(options);

        var controller = new AuthController(context, new PasswordHasher<Users>());
        var result = controller.CreateUser("testuser", "test@test.com", "PlainTextPassword1!");

        Assert.True(result);

        var savedUser = context.Users.Single(u => u.UserEmail == "test@test.com");
        Assert.Equal("testuser", savedUser.UserName);
        Assert.NotEqual("PlainTextPassword1!", savedUser.UserPassword);
    }
}

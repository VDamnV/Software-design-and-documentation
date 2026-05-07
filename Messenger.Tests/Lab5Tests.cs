using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Messenger.Api.Models;
using Messenger.Api.Services;
using Messenger.Api.Storage;
using Messenger.Api.Controllers;

namespace Messenger.Tests;

public class Lab5Tests
{
    private ApplicationDbContext GetInMemoryDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SendMessageAsync_ValidData_SavesAndReturnsMessage()
    {
        var context = GetInMemoryDbContext("TestDb_BusinessLogic_Positive");
        var service = new MessageService(context);
        
        var user = new User { Name = "Test User" };
        var conversation = new Conversation { Type = "direct" };
        context.Users.Add(user);
        context.Conversations.Add(conversation);
        await context.SaveChangesAsync();

        var result = await service.SendMessageAsync(user.Id, conversation.Id, "Hello World!");

        Assert.NotNull(result);
        Assert.Equal("Hello World!", result.Text);
        Assert.Equal(user.Id, result.SenderId);
        Assert.Equal("PersistedInQueue", result.Status);
    }

    [Fact]
    public async Task SendMessageAsync_EmptyText_ThrowsArgumentException()
    {
        var context = GetInMemoryDbContext("TestDb_BusinessLogic_Negative");
        var service = new MessageService(context);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => 
            service.SendMessageAsync("any-id", "any-id", "   "));

        Assert.Equal("Message text cannot be empty.", exception.Message);
    }

    [Fact]
    public async Task CreateUser_ValidName_ReturnsCreatedResult()
    {
        var context = GetInMemoryDbContext("TestDb_Auxiliary_Positive");
        var controller = new UsersController(context);
        var request = new CreateUserDto("Ivan Franko");

        var result = await controller.CreateUser(request);

        var createdResult = Assert.IsType<CreatedResult>(result);
        var createdUser = Assert.IsType<User>(createdResult.Value);
        Assert.Equal("Ivan Franko", createdUser.Name);
        Assert.NotEmpty(createdUser.Id);
    }

    [Fact]
    public async Task CreateUser_EmptyName_ReturnsBadRequest()
    {
        var context = GetInMemoryDbContext("TestDb_Auxiliary_Negative");
        var controller = new UsersController(context);
        var request = new CreateUserDto("");

        var result = await controller.CreateUser(request);

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        
        var errorObject = badRequestResult.Value;
        Assert.NotNull(errorObject);
        var errorProperty = errorObject.GetType().GetProperty("Error");
        Assert.Equal("User name cannot be empty.", errorProperty.GetValue(errorObject, null));
    }
}
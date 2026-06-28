using FluentAssertions;
using InterviewQuestion.Api.Features.Auth.Requests;
using InterviewQuestion.Api.Features.Auth.Services;
using InterviewQuestion.Api.Infrastructure.Authentication;
using InterviewQuestion.Api.Infrastructure.Data;
using InterviewQuestion.Api.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace InterviewQuestion.Api.Tests.Features.Auth.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_Should_Create_User_When_Email_Not_Exists()
    {
        await using var dbContext = CreateDbContext();
        var authService = CreateAuthService(dbContext);
        var passwordManager = new PasswordManager();

        var request = new RegisterUserRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "Password123!"
        };

        var result = await authService.RegisterAsync(request);

        result.UserId.Should().NotBeEmpty();
        result.FullName.Should().Be("Test User");
        result.Email.Should().Be("test@example.com");

        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == "test@example.com");

        user.Should().NotBeNull();
        user!.PasswordHash.Should().NotBe("Password123!");
        passwordManager.Verify("Password123!", user.PasswordHash).Should().BeTrue();
    }
    [Fact]
    public async Task RegisterAsync_Should_Throw_When_Email_Already_Exists()
    {
        await using var dbContext = CreateDbContext();
        var authService = CreateAuthService(dbContext);

        var request = new RegisterUserRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "Password123!"
        };

        await authService.RegisterAsync(request);

        var action = async () => await authService.RegisterAsync(request);

        await action.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Email already exists.");
    }

    [Fact]
    public async Task LoginAsync_Should_Return_Token_When_Credentials_Are_Valid()
    {
        await using var dbContext = CreateDbContext();
        var authService = CreateAuthService(dbContext);

        var registerRequest = new RegisterUserRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "Password123!"
        };

        await authService.RegisterAsync(registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var result = await authService.LoginAsync(loginRequest);

        result.Token.Should().NotBeNullOrWhiteSpace();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }
    [Fact]
    public async Task LoginAsync_Should_Throw_When_Password_Is_Invalid()
    {
        await using var dbContext = CreateDbContext();
        var authService = CreateAuthService(dbContext);

        await authService.RegisterAsync(new RegisterUserRequest
        {
            FullName = "Test User",
            Email = "test@example.com",
            Password = "Password123!"
        });

        var loginRequest = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword123!"
        };

        var action = async () => await authService.LoginAsync(loginRequest);

        await action.Should()
            .ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid email or password.");
    }
    [Fact]
    public async Task LoginAsync_Should_Throw_When_Email_Does_Not_Exist()
    {
        await using var dbContext = CreateDbContext();
        var authService = CreateAuthService(dbContext);

        var loginRequest = new LoginRequest
        {
            Email = "unknown@example.com",
            Password = "Password123!"
        };

        var action = async () => await authService.LoginAsync(loginRequest);

        await action.Should()
            .ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid email or password.");
    }
    private static AuthService CreateAuthService(AppDbContext dbContext)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = "UnitTestSecretKey12345678901234567890",
                ["Jwt:Issuer"] = "InterviewQuestion.Api",
                ["Jwt:Audience"] = "InterviewQuestion.Web"
            })
            .Build();

        var jwtTokenService = new JwtTokenService(configuration);
        var passwordManager = new PasswordManager();

        return new AuthService(dbContext, jwtTokenService, passwordManager);
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}
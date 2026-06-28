using InterviewQuestion.Api.Domain.Entities;
using InterviewQuestion.Api.Features.Auth.Requests;
using InterviewQuestion.Api.Features.Auth.Responses;
using InterviewQuestion.Api.Infrastructure.Authentication;
using InterviewQuestion.Api.Infrastructure.Data;
using InterviewQuestion.Api.Infrastructure.Security;
using InterviewQuestion.Api.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace InterviewQuestion.Api.Features.Auth.Services;

    public class AuthService(AppDbContext dbContext,JwtTokenService jwtTokenService,PasswordManager passwordManager)
    {
        public async Task<RegisterUserResponse> RegisterAsync(RegisterUserRequest request)
        {
        var email = request.Email.Trim().ToLower();

        var emailExists = await dbContext.Users
            .AnyAsync(x => x.Email == email);

        if (emailExists)
        {
            throw new InvalidOperationException("Email already exists.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = passwordManager.Hash(request.Password),            
            CreatedAt = DateTime.UtcNow,
            CreatedBy = SystemConstants.SystemUser
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        return new RegisterUserResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var email = request.Email.Trim().ToLower();

            var user = await dbContext.Users
                .FirstOrDefaultAsync(x => x.Email == email && x.IsActive);

            if (user is null)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var isPasswordValid = passwordManager.Verify(request.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            var tokenResult = jwtTokenService.GenerateToken(user);

            return new LoginResponse
            {
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAt
            };
        }
}
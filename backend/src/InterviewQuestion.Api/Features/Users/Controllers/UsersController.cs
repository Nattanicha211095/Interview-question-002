using System.IdentityModel.Tokens.Jwt;
using InterviewQuestion.Api.Common.Responses;
using InterviewQuestion.Api.Features.Users.Responses;
using InterviewQuestion.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InterviewQuestion.Api.Features.Users.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(AppDbContext dbContext) : ControllerBase
{
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<CurrentUserResponse>>> GetMe()
    {
        var userIdValue = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(ApiResponse<CurrentUserResponse>.Fail("Invalid token."));
        }

        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId && x.IsActive);

        if (user is null)
        {
            return NotFound(ApiResponse<CurrentUserResponse>.Fail("User not found."));
        }

        var response = new CurrentUserResponse
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email
        };

        return Ok(ApiResponse<CurrentUserResponse>.Ok(
            response,
            "Current user retrieved successfully."
        ));
    }
}
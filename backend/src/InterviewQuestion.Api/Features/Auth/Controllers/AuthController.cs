using InterviewQuestion.Api.Common.Responses;
using InterviewQuestion.Api.Features.Auth.Requests;
using InterviewQuestion.Api.Features.Auth.Responses;
using InterviewQuestion.Api.Features.Auth.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewQuestion.Api.Features.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<RegisterUserResponse>>> Register(RegisterUserRequest request)
    {
        var result = await authService.RegisterAsync(request);

        return Ok(ApiResponse<RegisterUserResponse>.Ok(
            result,
            "User registered successfully."
        ));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest request)
    {
        var result = await authService.LoginAsync(request);

        return Ok(ApiResponse<LoginResponse>.Ok(
            result,
            "Login successfully."
        ));
    }
}
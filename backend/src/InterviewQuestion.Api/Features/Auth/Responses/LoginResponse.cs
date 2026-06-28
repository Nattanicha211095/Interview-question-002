namespace InterviewQuestion.Api.Features.Auth.Responses;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
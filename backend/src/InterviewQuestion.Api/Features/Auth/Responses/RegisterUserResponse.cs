namespace InterviewQuestion.Api.Features.Auth.Responses;

public class RegisterUserResponse
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
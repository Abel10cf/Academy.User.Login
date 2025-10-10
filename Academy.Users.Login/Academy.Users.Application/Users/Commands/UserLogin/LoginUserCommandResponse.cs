namespace Academy.Users.Application.Users.Commands.UserLogin;

public class LoginUserCommandResponse
{
    public int userId { get; set; }
    public string firstName { get; set; } = string.Empty;
    public required string lastName { get; set; }
    public required string email { get; set; }
    public required string message { get; set; }
    public required string token { get; set; }
    public required int httpStatus { get; set; }
}

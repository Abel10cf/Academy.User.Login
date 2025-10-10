namespace Academy.Users.Application.Users.Commands.UserLogin;

public class LoginUserCommandRequest
{
    public string email {  get; set; } = string.Empty;
    public string password {  get; set; } = string.Empty;
}

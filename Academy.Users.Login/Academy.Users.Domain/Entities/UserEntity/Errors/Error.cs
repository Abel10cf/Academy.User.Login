namespace Academy.Users.Domain.Entities.UserEntity.Errors;

public class Error
{
    public int HttpStatus { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Code { get; set; } 
}

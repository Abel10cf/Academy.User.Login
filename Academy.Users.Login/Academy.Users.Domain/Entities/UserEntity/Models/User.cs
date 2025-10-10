using System.ComponentModel.DataAnnotations.Schema;

namespace Academy.Users.Domain.Entities.UserEntity.Models;

[Table("UsersLogin")]
public class User
{
    [Column("UserId")]
    public int userId { get; set; }

    [Column("FirstName")]
    public string firstName { get; set; } = null!;

    [Column("LastName")]
    public string lastName { get; set; } = null!;

    [Column("Email")]
    public string email { get; set; } = null!;

    [Column("PasswordHash")]
    public string passwordHash { get; set; } = null!;

    [Column("Status")]
    public string status { get; set; } = null!;
}

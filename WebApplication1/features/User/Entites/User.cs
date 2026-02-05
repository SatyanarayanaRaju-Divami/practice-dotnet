namespace WebApplication1.features.User.Entites;

using WebApplication1.Common.Enum;

public class User {
    public int Id { get;  set; }
    public string Username { get;  set; }

    public string Email { get;  set; }
    public string PasswordHash { get;  set; }
    public UserType UserType { get;  set; }

}
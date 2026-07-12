using User_Auth.Models;

public interface IUserRepository
{
    Task<User> Register(User user);

    Task<User?> SignIn(string username, string password);
}
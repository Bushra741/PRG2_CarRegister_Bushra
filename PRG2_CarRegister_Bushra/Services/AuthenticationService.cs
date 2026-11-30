
using PRG2_CarRegister_Bushra.Model;

namespace PRG2_CarRegister_Bushra.Services;

public class AuthenticationService : IAuthenticationService
{
    private User? currentUser;

    public User? Login(string username, string password)
    {
        if (username == "admin" && password == "password")
        {
            currentUser = new User("admin", true);
            return currentUser;
        }
        else
        {
            return null;
        }
    }

    public void Logout()
    {
        currentUser = null;
    }

    public User? GetCurrentUser()
    {
        return currentUser;
    }
}


using PRG2_CarRegister_Bushra.Model;

namespace PRG2_CarRegister_Bushra.Services;

public class AuthenticationService : IAuthenticationService
{
    private User? currentUser;

    public User? Login(string username, string password)
    {
        currentUser = new User(username, true);
        return currentUser;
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

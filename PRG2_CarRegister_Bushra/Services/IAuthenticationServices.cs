using PRG2_CarRegister_Bushra.Model;

namespace PRG2_CarRegister_Bushra.Services;

public interface IAuthenticationService
{
    User? Login(string username, string password);
    void Logout();
    User? GetCurrentUser();
}
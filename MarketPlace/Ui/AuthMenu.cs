using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;

public class AuthMenu
{
    private AuthService _authService { get;}
    // Now that I´ve split up responsibilites it makes more sense to return users. Previously this was just methods. 
    public void HandleRegisterUser()
    {
        Console.WriteLine("Register a new user: ");
        Console.WriteLine("Enter Username: ");
        string username = Console.ReadLine();
        Console.WriteLine("Enter password: ");
        string password = Console.ReadLine();
        _authService.RegisterUser(username, password);
    }
    
    public User HandleLoginUser()
    {
        Console.WriteLine("Login to your account: ");
        Console.WriteLine("Enter Username: ");
        string username = Console.ReadLine();
        Console.WriteLine("Enter password: ");
        string password = Console.ReadLine();
        return  _authService.AuthenticateUser(username,password);
    }
    
    public AuthMenu(AuthService authService)
    {
        _authService = authService;
    }
}
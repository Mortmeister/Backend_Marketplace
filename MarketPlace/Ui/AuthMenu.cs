using System.Linq.Expressions;
using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;


/// <summary>
/// AuthMenu handles UI related to authentication.
///
/// This class is responsible for registering new users and logging in existing users.
/// It communicates with AuthService to perform the actual authentication logic,
/// while handling input validation and user feedback in the console.
/// </summary>
public class AuthMenu
{
    private AuthService _authService { get;}
    
    public void HandleRegisterUser()
    {
        Console.WriteLine("Register a new user: ");
        Console.WriteLine("Enter Username: ");
        string username = "";
        while (true)
        { 
            username = Console.ReadLine();
            try
            {
                User.ValidateUsername(username);
                break;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            
        }
        Console.WriteLine("Enter password: (at least 1 number and uppercase letter) ");
        string password = "";
        while (true)
        {
         password = Helpers.ReadPassword();
         try
         {
             User.ValidatePassword(password);
             break;
         }
         catch (Exception e)
         {
             Console.WriteLine(e.Message);
         }
        }
        
        _authService.RegisterUser(username, password);
    }
    
    public User? HandleLoginUser()
    {
        while (true)
        {
            Console.WriteLine("Login to your account: ");
            Console.WriteLine("Enter Username: ");
            string username = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(username))
            {
                return null; 
            }
            Console.WriteLine("Enter password: ");
            string password = Helpers.ReadPassword();
            try
            {
                return  _authService.AuthenticateUser(username,password);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }    
        }
    }
    
    public AuthMenu(AuthService authService)
    {
        _authService = authService;
    }
}
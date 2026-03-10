using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;


// This is the UI that the user will navigate and use. 
// First we create authService from AuthService. This can now be accessed from anywhere inside Main Menu. 

// MainMenu is a constructor. When we create a new instance in program.cs this runs. 
// When we write new MainMenu(authService) this is the object that is passed from program.cs. 

public class MainMenu
{
   private AuthService _authService { get;}

   public MainMenu(AuthService authenticationService)
   {
      _authService = authenticationService;
   }

   public void ShowMenu()
   {
      Console.WriteLine("Please select an option");
      Console.WriteLine("1. Register");
      Console.WriteLine("2. Login");
      Console.WriteLine("3. Exit");
   }
   private void HandleRegisterUser()
   {
      Console.WriteLine("Register a new user: ");
      Console.WriteLine("Enter Username: ");
      string username = Console.ReadLine();
      Console.WriteLine("Enter password: ");
      string password = Console.ReadLine();
      _authService.RegisterUser(username, password);
      Console.WriteLine($"Registered new user: {username}");
   }

   private void HandleLoginUser()
   {
      Console.WriteLine("Login to your account: ");
      Console.WriteLine("Enter Username: ");
      string username = Console.ReadLine();
      Console.WriteLine("Enter password: ");
      string password = Console.ReadLine();
      _authService.AuthenticateUser(username, password);
      Console.WriteLine($"Welcome: {username}");
   }

   private void InvalidOption()
   {
      Console.WriteLine("Invalid option");
   }

   private void ExitMessage()
   {
      Console.WriteLine($"Goodbye! We hope to see you again soon");
   }
   
   public void RunMenuLoop()
   {
      while (true){
         ShowMenu();
         string choice = Console.ReadLine();
           switch (choice)
      {
         case "1":
            try
            {
               HandleRegisterUser();
            }
            catch (Exception ex)
            {
               Console.WriteLine($"error message: {ex}");
            }
            break;
         case "2":
            try
            {
               HandleLoginUser();
            }
            catch (Exception ex)
            {
               Console.WriteLine($"error message: {ex}");
            }
            
            break;
         case "3":
            ExitMessage();
            return;
         default:
            InvalidOption();
            break;
      }
      }
   }

   public void Show()
   {
      Console.WriteLine("Welcome to the Marketplace");
      RunMenuLoop();
   }
}


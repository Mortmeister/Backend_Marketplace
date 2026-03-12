using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;


// This is the UI that the user will navigate and use. 
// First we create authService from AuthService. This can now be accessed from anywhere inside Main Menu. 

// MainMenu is a constructor. When we create a new instance in program.cs this runs. 
// When we write new MainMenu(authService) this is the object that is passed from program.cs. 

public class MainMenu
{
   User currentUser = null;
   private AuthService _authService { get;}
   private MarketplaceService _marketplaceService { get;}

   public MainMenu(AuthService authenticationService , MarketplaceService marketplaceService)
   {
      _authService = authenticationService;
      _marketplaceService = marketplaceService;
   }
   
   public void ShowLoggedInMenu()
   {
      if (currentUser != null)
      {
         Console.WriteLine($"Logged in: {currentUser.Username}");
         Console.WriteLine("Please select an option");
         Console.WriteLine("1. Create a listing");
      }
   }

   public void RunLoggedInMenu()
   {
      while (true)
      {
         ShowLoggedInMenu();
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
              ExitMessage();
              return;
            default:
               InvalidOption();
               break;
         }
      }
   }
   


   // AUTH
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
      currentUser = _authService.AuthenticateUser(username,password);
      Console.WriteLine($"Welcome: {username}");
   }
   
   // UI STRUCTURE
   // 1. SHOW LISTING
   // 2.SHOW AVAILABLE LISTINGS
   // 2. SEE LISTINGS BY CATEGORY
   // 2. SEARCH FOR LISTING
   // 
   private void ShowAvailableListings()
   {
      Console.WriteLine("Available listings");
      foreach (var product in _marketplaceService.GetAllAvailableListings())
      {
         Console.WriteLine($"{product.Id}: {product.Title}");
      }
   }
   private void ShowListingsDetails(int id)
   {
      // where the input from the user matches the id. 
      ItemListing productById =_marketplaceService.GetListingById(id);
      if (productById != null)
      {
         Console.WriteLine($"Title: {productById.Title}");
         Console.WriteLine($"Price: {productById.Price}");
         Console.WriteLine($"Description: {productById.Description}");
         Console.WriteLine($"Condition: {productById.Condition}");
         Console.WriteLine($"Category: {productById.Category}");
         Console.WriteLine($"ListingStatus: {productById.ListingStatus}");
         Console.WriteLine($"Seller: {productById.Seller.Username}");   
      }
      else
      {
         Console.WriteLine($"No available listings with id {id}");
      }
      
   }
   
 
   // UI MESSAGES
   private void InvalidOption()
   {
      Console.WriteLine("Invalid option");
   }

   private void ExitMessage()
   {
      Console.WriteLine($"Goodbye! We hope to see you again soon");
   }
   
   public void ShowMenu()
   {
      Console.WriteLine("Please select an option");
      Console.WriteLine("1. Register");
      Console.WriteLine("2. Login");
      Console.WriteLine("3. Browse available listings");
      Console.WriteLine("4. Exit");
   }
   
   public void RunMenuLoop()
   {
      while (true)
      {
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
               RunLoggedInMenu();
            }
            catch (Exception ex)
            {
               Console.WriteLine($"error message: {ex}");
            }
            
            break;
         case "3":
            try
            {
               ShowAvailableListings();
               Console.WriteLine("Please select a listing");
               int productChoice= Convert.ToInt32(Console.ReadLine());
               ShowListingsDetails(productChoice);
            }
            catch (Exception ex)
            {
               Console.WriteLine($"error message: {ex.Message}");
            }
            
            break;
         case "4":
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


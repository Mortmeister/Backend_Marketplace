using System.Diagnostics.CodeAnalysis;
using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;


// This is the UI that the user will navigate and use. 
// First we create authService from AuthService. This can now be accessed from anywhere inside Main Menu. 

// MainMenu is a constructor. When we create a new instance in program.cs this runs. 
// When we write new MainMenu(authService) this is the object that is passed from program.cs. 

// UI STRUCTURE
// 1. SHOW LISTING
// 2.SHOW AVAILABLE LISTINGS
// 2. SEE LISTINGS BY CATEGORY
// 2. SEARCH FOR LISTING
// 




public class MainMenu
{
   User _currentUser;
   ItemListing? _currentListing;
   private AuthService _authService { get; }
   private MarketplaceService _marketplaceService { get; }

   private AuthMenu _authMenu { get; }
   private ListingMenu _listingMenu { get; }
   private CreateListingMenu _createListingMenu { get; }
   private TransactionMenu _transactionMenu { get; }
   private List<Transaction> _transactions { get; }

   public MainMenu(AuthService authenticationService, MarketplaceService marketplaceService)
   {
      _authService = authenticationService;
      _marketplaceService = marketplaceService;
      _authMenu = new AuthMenu(_authService);
      _listingMenu = new ListingMenu(_marketplaceService);
      _createListingMenu = new CreateListingMenu(_marketplaceService);
      _transactionMenu = new TransactionMenu();
      _transactions = new List<Transaction>();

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

   // MENU LOOPS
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
                  _authMenu.HandleRegisterUser();
               }
               catch (Exception ex)
               {
                  Console.WriteLine($"error message: {ex}");
               }

               break;
            case "2":
               try
               {
                  _currentUser = _authMenu.HandleLoginUser();
                  RunLoggedInMenu();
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
                  _createListingMenu.HandleCreateListing(_currentUser);
               }
               catch (Exception ex)
               {
                  Console.WriteLine($"error message: {ex}");
               }

               break;
            case "2":
               try
               {
                  _listingMenu.ShowAvailableListings();
                  Console.WriteLine("Please select a listing");
                  int productChoice = Convert.ToInt32(Console.ReadLine());
                  _listingMenu.ShowListingsDetails(productChoice);
                  _currentListing = _marketplaceService.GetListingById(productChoice);
                  HandlePurchase(_currentListing);
               }
               catch (Exception ex)
               {
                  Console.WriteLine($"error message: {ex.Message}");
               }

               break;
            case "3":
               try
               {
                  _listingMenu.HandleSearchListing();
                  // This could be made into a method
                  Console.WriteLine("Please select a listing");
                  int productChoice = Convert.ToInt32(Console.ReadLine());
                  _listingMenu.ShowListingsDetails(productChoice);
               }
               catch (Exception e)
               {
                  Console.WriteLine(e.Message);
               }

               break;
            case "4":
               try
               {
                  _listingMenu.HandleFilterListing();
                  // This could be made into a method
                  Console.WriteLine("Please select a listing");
                  int productChoice = Convert.ToInt32(Console.ReadLine());
                  _listingMenu.ShowListingsDetails(productChoice);
                  _currentListing = _marketplaceService.GetListingById(productChoice);
                  HandlePurchase(_currentListing);
               }
               catch (Exception e)
               {
                  Console.WriteLine(e.Message);
               }

               break;
            case "5":
                  SeeTransactionList();
                  return;
            case "6":
               SeeProductsForSale();
               return;
            case "7":
               SeeSales();
               return;
            case "8":
               ExitMessage();
               return;
            default:
               InvalidOption();
               break;
         }
      }
   }

   // MENU INTERFACE
   public void ShowMenu()
   {
      Console.WriteLine("Please select an option");
      Console.WriteLine("1. Register");
      Console.WriteLine("2. Login");
      Console.WriteLine("3. Exit");
   }

   public void ShowLoggedInMenu()
   {
      if (_currentUser != null)
      {
         Console.WriteLine($"Logged in: {_currentUser.Username}");
         Console.WriteLine("Please select an option");
         Console.WriteLine("1. Create a listing");
         Console.WriteLine("2. Browse available listings");
         Console.WriteLine("3. Search for listings");
         Console.WriteLine("4. Filter by category");
         Console.WriteLine("5. My purchases");
         Console.WriteLine("6. My Items for sale");
         Console.WriteLine("7. My sales");
         Console.WriteLine("8. Log out");
      }
   }

   public void ShowPurchaseOptions()
   {
      Console.WriteLine("Chose an option");
      Console.WriteLine("1. Purchase");
      Console.WriteLine("2. Go back");
   }

   public void Show()
   {
      Console.WriteLine("Welcome to the Marketplace");
      RunMenuLoop();
   }
   
   public void SeeTransactionList()
{
    foreach (var product in _currentUser.Purchases)
    {
        Console.WriteLine($"Title: {product.ItemListing.Title}");
        Console.WriteLine($"Description: {product.ItemListing.Price}");
        Console.WriteLine($"Seller: {product.ItemListing.Seller.Username}");
        Console.WriteLine($"Buyer: {_currentUser.Username}");
    }
}

   public void SeeProductsForSale()
   {
      foreach (var product in _currentUser.Items)
      {
         Console.WriteLine($"Title: {product.Title}");
      }
   }
   public void SeeSales()
   {
      foreach (var product in _currentUser.Sales)
      {
         Console.WriteLine($"Title: {product.ItemListing.Title}");
         Console.WriteLine($"Description: {product.ItemListing.Buyer.Username}");
      }
   }
   
   public void HandlePurchase(ItemListing itemListing)
   {
      while (true)
      {
         ShowPurchaseOptions();
         string option = Console.ReadLine();   
      
         switch (option)
         {
            case "1":
            {
               _marketplaceService.PurchaseListing(_currentUser, itemListing);
               return;
            }
            case "2":
            {
               return;
            }
            default:
               InvalidOption();
               break;
         }
      }
   }
   
}




// Old menu before refactor.
/*public class MainMenu
{
   User currentUser = null;
   private AuthService _authService { get;}
   private MarketplaceService _marketplaceService { get;}

   public MainMenu(AuthService authenticationService , MarketplaceService marketplaceService)
   {
      _authService = authenticationService;
      _marketplaceService = marketplaceService;
   }
   
   
   // We want a global method for choices when picking a category and condition. It should be dynammic, meaning that if the length of values in an 
   // enum is five. Only choice between 1-5 is valid.  int min should be 1 and max should be list.length.
   
   
   private void ShowConditions(){
      var conditions = HandleEnumToList<Condition>();
   
      int counter = 1;
      foreach (Condition condition in conditions)
      {
         Console.WriteLine($"{counter}: {condition}");
         counter++;
      }
   }

   int GetValidChoice(int min, int max)
   {
      while (true)
      {
         if (int.TryParse(Console.ReadLine(), out int choice)
             && choice >= min && choice <= max)
         {
            return choice;
         }

         Console.Write("Invalid selection. Try again: ");
      }
   }
   
   //
   List<T> HandleEnumToList<T>(){
    return Enum.GetValues(typeof(T)).Cast<T>().ToList();
   }
   
   Condition SelectConditions(){
      Console.WriteLine("Enter Condition: ");
      ShowConditions();
         var conditions = HandleEnumToList<Condition>();
         return conditions[GetValidChoice(1, conditions.Count)-1];
   }
   
   Category SelectCategory(){
      Console.WriteLine("Enter Category: ");
      ShowCategories();
         var categories = HandleEnumToList<Category>();
          
         return categories[GetValidChoice(1, categories.Count)-1];
   }
   
   private void ShowCategories(){
      var categories = HandleEnumToList<Category>();
   
      int counter = 1;
      foreach (Category category in categories)
      {
         Console.WriteLine($"{counter}: {category}");
         counter++;
      }
   }

   private void HandleSearchListing()
   {
      Console.WriteLine("Search Listing by title or description");
      string? title = Console.ReadLine();

      foreach (var match in _marketplaceService.GetListingByKeyword(title))
      {
         Console.WriteLine($"{match.Id}: {match.Title}");
      }
   }
   
   private void HandleCreateListing()
   {
      
      Console.WriteLine("Create listing");
      Console.WriteLine("Enter Title: ");
      string title = Console.ReadLine();
      
      Console.WriteLine("Enter Description: ");
      string description = Console.ReadLine();
      
      Console.WriteLine("Enter Price: ");
      int price;
      while (true) 
      {
         // For now we will force a price. One could imagine it is possible to give away free stuff. 
         string input = Console.ReadLine();
         bool success = int.TryParse(input, out price);
         if (success && price > 0)
         {
            break;
         }

         if (!success)
         {
            Console.WriteLine("Price must be a number");
         }

         if (price <= 0)
         {
            Console.WriteLine("Price must be greater than zero ");  
         }
      }
      _marketplaceService.CreateListing(title,description, price, SelectConditions(), SelectCategory(),currentUser );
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
   
   
   // MENUS
   
   
   // MENU LOOPS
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
               try
               {
                  HandleSearchListing();
                  Console.WriteLine("Please select a listing");
                  int productChoice= Convert.ToInt32(Console.ReadLine());
                  ShowListingsDetails(productChoice);
               }
               catch (Exception e)
               {
                  Console.WriteLine(e.Message);
               }
               break;
            case "5":
               ExitMessage();
               return;
            default:
               InvalidOption();
               break;
         }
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
                  HandleCreateListing();
               }
               catch (Exception ex)
               {
                  Console.WriteLine($"error message: {ex}");
               }
               break;
            case "2":
               try
               {
                  ShowAvailableListings();
                  Console.WriteLine("Please select a listing");
                  int productChoice= Convert.ToInt32(Console.ReadLine());
                  ShowListingsDetails(productChoice);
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
   
   // MENU INTERFACE
   public void ShowMenu()
   {
      Console.WriteLine("Please select an option");
      Console.WriteLine("1. Register");
      Console.WriteLine("2. Login");
      Console.WriteLine("3. Browse available listings");
      Console.WriteLine("4. Search for listings");
      Console.WriteLine("5. Exit");
   }
   
   public void ShowLoggedInMenu()
   {
      if (currentUser != null)
      {
         Console.WriteLine($"Logged in: {currentUser.Username}");
         Console.WriteLine("Please select an option");
         Console.WriteLine("1. Create a listing");
         Console.WriteLine("2. Browse available listings");
         Console.WriteLine("3. Log out");
      }
   }

   public void Show()
   {
      Console.WriteLine("Welcome to the Marketplace");
      RunMenuLoop();
   }
}*/


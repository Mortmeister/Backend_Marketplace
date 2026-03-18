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
   
   // superficial?
   private TransactionMenu _transactionMenu { get; }
   // superficial? 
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
                  /*int productChoice = Helpers.UiHelper.SelectFromList()*/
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
                  _currentListing = _marketplaceService.GetListingById(productChoice);
                  HandlePurchase(_currentListing);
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
                  SeePurchases();
                  break;
            case "6":
               SeeMyListings();
               break;
            case "7":
               SeeSales();
               break;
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
         Console.WriteLine("6. My Listings");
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
   public void ShowEditOptions()
   {
      Console.WriteLine("Chose an option");
      Console.WriteLine("1. Edit a listing");
      Console.WriteLine("2. Go back");
   }

   public void Show()
   {
      Console.WriteLine("Welcome to the Marketplace");
      RunMenuLoop();
   }
   
   public void SeePurchases()
   {
       foreach (var product in _currentUser.Purchases)
       {
          if (_currentUser.Purchases != null)
          {
             Console.WriteLine($"Title: {product.ItemListing.Title}");
             Console.WriteLine($"Description: {product.ItemListing.Price}");
             Console.WriteLine($"Seller: {product.ItemListing.Seller.Username}");
             Console.WriteLine($"Buyer: {_currentUser.Username}");
             Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
             Console.Write($"Review comment: {product.ItemListing.Review.Comment}");
          }
       }

       if (_currentUser.Purchases.Count == 0)
       {
         Console.WriteLine("No purchases yet.");
       }
       
       Console.WriteLine("Press any key to continue");
       Console.ReadKey();
   }

   
   // When someone purchases my product, it should not be visible in My Listings. 
   public void SeeMyListings()
   {
      
      if (_currentUser.Items.Count == 0)
      {
         Console.WriteLine("You have no active listings for sale.");
         Console.WriteLine("Press any key to continue");
         Console.ReadKey();
         return;
      }
      
      while (true)
      {
         Console.WriteLine("My listings");
         foreach (var product in _currentUser.Items)
         {
            if (product.ListingStatus == ListingStatus.Available)
            {
              Console.WriteLine($"{product.Id}: {product.Title}");
            }
         }
         Console.WriteLine("Select an option");
         Console.WriteLine("1. Edit listing");
         Console.WriteLine("2. Go back");
         string option =  Console.ReadLine();
         switch (option)
         {
            case "1":
               Console.WriteLine("Enter id of listing to edit");
               int id = int.Parse(Console.ReadLine());
               _currentListing = _marketplaceService.GetListingById(id);
               _createListingMenu.HandleEditListing(_currentUser, _currentListing);
               break;
            case "2":
               return;
            default:
               InvalidOption();
               break;
         }
      }
   }
   public void SeeSales()
   {
      foreach (var product in _currentUser.Sales)
      {
         if (_currentUser.Sales.Count != 0)
         {
            Console.WriteLine($"Title: {product.ItemListing.Title}");
            Console.WriteLine($"Description: {product.ItemListing.Buyer.Username}");
            Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
            Console.Write($"Review comment: {product.ItemListing.Review.Comment}");   
         }
      }

      if (_currentUser.Sales.Count == 0)
      {
         Console.WriteLine("You haven't made any sales yet");
      }
      
      Console.WriteLine($"Average rating: {_marketplaceService.CalculateReviewAverage(_currentUser)}");
      Console.WriteLine("Press any key to continue");
      Console.ReadKey();
   }

   public void HandleReview()
   {
      Console.WriteLine("Please leave a review");
      Console.WriteLine("Please leave a score 1-6");
      int score;
      while (true) 
      {
         // For now we will force a price. One could imagine it is possible to give away free stuff. 
         string input = Console.ReadLine();
         bool success = int.TryParse(input, out score);
         if (success && score > 0 && score <= 6)
         {
            break;
         }

         if (!success)
         {
            Console.WriteLine("Score must be a number");
         }

         if (success && score <= 0)
         {
            Console.WriteLine("A score must be greater than zero ");  
         }
         if (success &&  score >= 6)
         {
            Console.WriteLine("A score cannot be higher than 6 ");  
         }
         
      }
      Console.WriteLine("Please leave a comment (optional");
      string comment = Console.ReadLine();
      _marketplaceService.LeaveReview(_currentListing, score, comment);
      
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
               HandleReview();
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

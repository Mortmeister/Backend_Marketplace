using System.Diagnostics.CodeAnalysis;
using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;
namespace MarketPlace.Ui;


/// <summary>
/// This is the main entry point for the console UI.
///
/// This class handles authentication and user interactions,
/// and navigates the user between different menu options. 
///
/// It maintains the current user session and controls the main application loop.
/// </summary>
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
   
   

   public MainMenu(AuthService authenticationService, MarketplaceService marketplaceService)
   {
      _authService = authenticationService;
      _marketplaceService = marketplaceService;
      _authMenu = new AuthMenu(_authService);
      _listingMenu = new ListingMenu(_marketplaceService);
      _createListingMenu = new CreateListingMenu(_marketplaceService);
      _transactionMenu = new TransactionMenu(_marketplaceService);
   }


   private void SelectListing()
   {
      Console.WriteLine("Please select a listing");
      if (!int.TryParse(Console.ReadLine(), out int productChoice))
      {
         Helpers.InvalidOption();
         return;
      }
      _listingMenu.ShowListingsDetails(productChoice);
      _currentListing = _marketplaceService.GetListingById(productChoice);
      if (_currentListing == null)
      {
         Console.WriteLine("Invalid listing selected");
         return;
      }
      _transactionMenu.HandlePurchase(_currentListing, _currentUser);
   }

   // MENU LOOPS
   public void RunMenuLoop()
   {
      while (true)
        
      {
         Helpers.ShowMenu();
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
                  if (_currentUser == null)
                  {
                     break;
                  }
                  RunLoggedInMenu();
               }
               catch (Exception ex)
               {
                  Console.WriteLine($"error message: {ex}");
               }

               break;
            case "3":
               Helpers.ExitMessage();
               return;
            default:
               Helpers.InvalidOption();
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
                  var availableListingResult = _marketplaceService.GetAllAvailableListings();
                  _listingMenu.ShowAvailableListings();
                  if (availableListingResult.Count > 0)
                  {
                     SelectListing();
                  }
               }
               catch (Exception ex)
               {
                  Console.WriteLine(ex.Message);
               }

               break;
            case "3":
               try
               {
                  var searchResult = _listingMenu.HandleSearchListing();
                  if (searchResult.Count > 0)
                  {
                     SelectListing();
                  }
               }
               catch (Exception e)
               {
                  Console.WriteLine(e.Message);
               }

               break;
            case "4":
               try
               {
                  var categoryResult = _listingMenu.HandleFilterListing();
                  if (categoryResult.Count > 0)
                  {
                     SelectListing();
                  }
               }
               catch (Exception e)
               {
                  Console.WriteLine(e.Message);
               }

               break;
            case "5":
                  _transactionMenu.SeePurchases(_currentUser);
                  break;
            case "6":
               _listingMenu.SeeMyListings(_currentUser);
               break;
            case "7":
               _transactionMenu.SeeSales(_currentUser);
               break;
            case "8":
               Helpers.ExitMessage();
               return;
            default:
               Helpers.InvalidOption();
               break;
         }
      }
   }

   // MENU INTERFACE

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
         Console.WriteLine($"5. My purchases ({_currentUser.Purchases.Count})");
         Console.WriteLine($"6. My Listings ({_currentUser.Items.Count}) ");
         Console.WriteLine($"7. My sales ({_currentUser.Sales.Count})");
         Console.WriteLine("8. Log out");
      }
   }
   
   public void Show()
   {
      Console.WriteLine("Welcome to the Marketplace");
      RunMenuLoop();
   }
}

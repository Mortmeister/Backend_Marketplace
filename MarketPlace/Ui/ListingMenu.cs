using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;
namespace MarketPlace.Ui;


/// <summary>
/// This file contains console UI related to viewing, searching, filtering, and managing listings.
///
/// This class interacts with MarketplaceService to retrieve and display data,
/// and enables user actions such as editing and deleting listings.
///
/// </summary>

public class ListingMenu
{
    private MarketplaceService _marketplaceService { get; }
    private CreateListingMenu _createListingMenu;
    
    
    //  GetValidUserListing prompts the user to select a valid listing that belongs to them.
    //  It validates input, ensures the listing exists, belongs to the user,
    //  and is still available.
    //  Returns null if the user chooses to go back.
    private ItemListing? GetValidUserListing(User currentUser)
    {
        while (true)
        {
            Console.WriteLine("Enter listing ID (or 0 to go back):");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Helpers.InvalidOption();
                continue;
            }

            if (id == 0)
            {
                return null;
            }

            var listing = _marketplaceService.GetListingById(id);

            if (listing == null)
            {
                Console.WriteLine("Listing not found.");
                continue;
            }

            if (listing.Seller != currentUser)
            {
                Console.WriteLine("You can only modify your own listings.");
                continue;
            }

            if (listing.ListingStatus != ListingStatus.Available)
            {
                Console.WriteLine("Listing is not available.");
                continue;
            }

            return listing;
        }
    }
    
    public List<ItemListing> HandleSearchListing()
    {
        Console.WriteLine("Search Listing by title or description");
        string? title = Console.ReadLine();

        if (String.IsNullOrEmpty(title))
        {
            Console.WriteLine("No keyword was entered");
            return new List<ItemListing>();
        }

        var result = _marketplaceService.GetListingByKeyword(title);
        
        if (result == null || result.Count == 0 )
        {
            Console.WriteLine("No listing was found with that keyword");
            return new List<ItemListing>();
        }

        foreach (var match in result)
        {
            Console.WriteLine($"{match.Id}: {match.Title}");
        }
        return result;
    }

    public List<ItemListing> HandleFilterListing()
    {
        _createListingMenu = new CreateListingMenu(_marketplaceService);
        Console.WriteLine("Filter Listing by category");
        var category = _createListingMenu.SelectCategory();
        var result = _marketplaceService.GetListingByCategory(category);
        if (result == null || result.Count == 0 )
        {
            Console.WriteLine("No listing was found with that category");
            return new List<ItemListing>();
        }
        
        foreach (var match in result)
        {
            Console.WriteLine($"{match.Id}: {match.Title}");
        }
        return result;
    }
    
  
    
    public void ShowAvailableListings()
    {
        

        var availableListings = _marketplaceService.GetAllAvailableListings();
        if (availableListings.Count == 0)
        {
            Console.WriteLine("No available listings");
            return;
        }
        
        Console.WriteLine("Available listings");
        Console.WriteLine($"{"ID", -5 } {"Title", -20} {"Price", -10} {"Condition", -10} {"Category", -10}");
        
        foreach (var product in availableListings)
        {
            Console.WriteLine($"{product.Id, -5} {product.Title, -20} {product.Price, -10} {product.Condition, -10} {product.Category,-10}");
            
        }
    }
    
    public void ShowListingsDetails(int id)
    {
        // where the input from the user matches the id. 
        ItemListing productById =_marketplaceService.GetListingById(id);
        if (productById != null)
        {
            Console.WriteLine($"====={productById.Title}=====");
            Console.WriteLine($"Seller: {productById.Seller.Username}");   
            Console.WriteLine($"Price: {productById.Price}");
            Console.WriteLine($"Condition: {productById.Condition}");
            Console.WriteLine($"Category: {productById.Category}");
            Console.WriteLine($"Description: {productById.Description}");
            Console.WriteLine("______________________________");
        }
        else
        {
            Console.WriteLine($"No available listings with id {id}");
        }
    }
    
    
    
    // SeeMyListings displays the current user's listings and allows them to edit or delete.
    // Only listings that are available can be modified.
    // Users can only manage their own listings.
    // Provides navigation options to edit, delete, or return.
    
    public void SeeMyListings(User currentUser)
    {
        _createListingMenu = new CreateListingMenu(_marketplaceService);
        var availableListings = currentUser.Items.Where(l => l.ListingStatus == ListingStatus.Available).ToList();
        if (availableListings.Count == 0)
        {
            Console.WriteLine("You have no active listings for sale.");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        }
      
        while (true)
        {
            Console.WriteLine("My listings");
            foreach (var product in availableListings)
            {
                Console.WriteLine($"{product.Id}: {product.Title}");
            }

            Helpers.ShowEditOptions();
            string option =  Console.ReadLine();
            switch (option)
            {
                case "1":
                    Console.WriteLine($"Enter id of listing to edit");
                    
                        var currentListing = GetValidUserListing(currentUser);
                        if (currentListing == null)
                        {
                            break;
                        }
                        _createListingMenu.HandleEditListing(currentUser, currentListing);
                        break;    
                case "2":
                    Console.WriteLine("Enter id of listing to delete");
                    var listing = GetValidUserListing(currentUser);
                    if (listing == null)
                    {
                        break;
                    }
                    _createListingMenu.HandleDeleteListing(currentUser, listing);
                    break;
                case "3":
                    return;
                default:
                    Helpers.InvalidOption();
                    break;
            }
        }
    }

    public ListingMenu(MarketplaceService marketplaceService)
    {
        _marketplaceService = marketplaceService;
    }
}
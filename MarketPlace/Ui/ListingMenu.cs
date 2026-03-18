using MarketPlace.Logic;
using MarketPlace.Models;
namespace MarketPlace.Ui;

public class ListingMenu
{
    private MarketplaceService _marketplaceService { get; }
    private CreateListingMenu _createListingMenu;
    private MainMenu _mainMenu { get; }

    public void HandleSearchListing()
    {
        Console.WriteLine("Search Listing by title or description");
        string? title = Console.ReadLine();

        foreach (var match in _marketplaceService.GetListingByKeyword(title))
        {
            Console.WriteLine($"{match.Id}: {match.Title}");
        }
    }

    public void HandleFilterListing()
    {
        _createListingMenu = new CreateListingMenu(_marketplaceService);
        Console.WriteLine("Filter Listing by category");
        var category = _createListingMenu.SelectCategory();
        foreach (var match in _marketplaceService.GetListingByCategory(category))
        {
            Console.WriteLine($"{match.Id}: {match.Title}");
        }
    }
    
  
    
    public void ShowAvailableListings()
    {
        Console.WriteLine("Available listings");
        Console.WriteLine($"{"ID", -5 } {"Title", -20} {"Price", -10} {"Condition", -10} {"Category", -10}");
        foreach (var product in _marketplaceService.GetAllAvailableListings())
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

    public ListingMenu(MarketplaceService marketplaceService)
    {
        _marketplaceService = marketplaceService;
    }
}
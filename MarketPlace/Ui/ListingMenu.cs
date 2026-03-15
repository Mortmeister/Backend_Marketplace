using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;

public class ListingMenu
{
    private MarketplaceService _marketplaceService { get; }
    private CreateListingMenu _createListingMenu;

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
        foreach (var product in _marketplaceService.GetAllAvailableListings())
        {
            Console.WriteLine($"{product.Id}: {product.Title}");
        }
    }
    
    public void ShowListingsDetails(int id)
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

    public ListingMenu(MarketplaceService marketplaceService)
    {
        _marketplaceService = marketplaceService;
    }
}
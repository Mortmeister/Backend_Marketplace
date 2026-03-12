using MarketPlace.Enums;
using MarketPlace.Models;

namespace MarketPlace.Logic;

/// <summary>

/*Responsibilities:
Store all items
Create new listings
Retrieve all listings
Retrieve listings by seller
Handle purchasing of listings
Edit a listing
Delete a listing
Leave a review
Fetch all reviews
*/
/// </summary>


public class MarketplaceService
{
    private List<ItemListing> Listings { get; } = new List<ItemListing>();

    public void CreateListing(string title, string? description, int price, Condition condition, Category? category, User seller)
    {
        ItemListing newItem = new ItemListing(title, price, condition, seller);
        newItem.Category = category ?? Category.Other;
        
        if (!string.IsNullOrWhiteSpace(description))
        {
            newItem.Description = description;
        }
        else
        {
            newItem.Description = "No description has been added to this listing";
        }
        Listings.Add(newItem);
        seller.Items.Add(newItem);
    }
    
    public List<ItemListing> GetAllAvailableListings()
    {
        return Listings
            .Where(l =>l.ListingStatus == ListingStatus.Available).ToList();
    }
    
    
    // Need to say ItemListing? because if the LINQ query cant find a matching product it returns null. 
    public ItemListing? GetListingById(int id)
    {
        // where the input from the user matches the id. 
        ItemListing? productById = GetAllAvailableListings().FirstOrDefault(l => l.Id == id);
        return productById;
    }
}
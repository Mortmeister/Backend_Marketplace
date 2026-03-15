using System.Security.Cryptography;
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


    public void CreateListing(string title, string? description, decimal price, Condition condition, Category? category, User seller)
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

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }
        
        Listings.Add(newItem);
        seller.Items.Add(newItem);
    }

    
    // When a purchase is made, the transaction should be stored in both the seller and the buyers transaction list. 
    // We ensure the buyer is not the seller first and foremost. 
    // Then we say that the buyer == User buyer,
    // We add the purchase to the transaction list purchases
    // and vice versa add the transaction to the sales list. 
    public void PurchaseListing( User buyer,ItemListing product)
    {
        Transaction purchase = new Transaction(buyer, product);
        product.ListingStatus = ListingStatus.Sold;
        

        if (purchase.ItemListing.Seller == buyer)
        {
            throw new Exception("Seller cannot buy their own items");
        }
        product.Buyer =  buyer;
        buyer.Purchases.Add(purchase);
        product.Seller.Sales.Add(purchase);
    }


    
    public List<ItemListing> GetAllAvailableListings()
    {
        return Listings
            .Where(l =>l.ListingStatus == ListingStatus.Available).ToList();
    }
    
    
    
    public ItemListing? GetListingById(int id)
    {
        // where the input from the user matches the id. 
        ItemListing? productById = GetAllAvailableListings().FirstOrDefault(l => l.Id == id);
        return productById;
    }

    
    // this returns a list. If not null, we need to display the title of the product in question.
    public List <ItemListing>? GetListingByKeyword(string title)
    {
        return GetAllAvailableListings().Where(l => l.Title.ToLower().Contains(title.ToLower()) || l.Description.ToLower().Contains(title.ToLower())).ToList();
    }

    public List<ItemListing>? GetListingByCategory(Category category)
    {
        return GetAllAvailableListings().Where(l => l.Category == category).ToList();
    }
}
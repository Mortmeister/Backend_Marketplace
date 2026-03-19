using System.Security.Cryptography;
using MarketPlace.Enums;
using MarketPlace.Models;

namespace MarketPlace.Logic;

/// <summary>
/// This file handles the core logic related to marketplace functionality.
///
///   Responsibilities include:
/// - Managing listings (create, edit, delete)
/// - Retrieving listings (all, by category, by keyword)
/// - Handling purchases and transactions
/// - Managing reviews and calculating average ratings
/// 
/// </summary>


public class MarketplaceService
{
    private List<ItemListing> Listings { get; } = new List<ItemListing>();


    // This method creates a new listing. It creates a new ItemListing object and adds it to Listings and the seller’s items list.
    // Validates input such as price and ensures the title is unique.
    // Sets default values for optional fields like description and category.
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

        if (Listings.Any(l => l.Title.ToLower() == title.ToLower()))
        {
            throw new Exception($"{newItem.Title} is already in use. Please choose another one");
        }
        
        Listings.Add(newItem);
        seller.Items.Add(newItem);
    }

    // This method finds an existing listing and updates its properties.
    // We ensure that only the original seller can edit the listing. 
    public void EditListing(string title, string? description, decimal price, Condition condition, Category? category, ItemListing product)
    {
        ItemListing existing = GetListingById(product.Id);

        if (product.Seller.Username != existing.Seller.Username)
        {
            throw new Exception("You cannot edit this listing");
        }
        existing.Title = title;
        existing.Description = description;
        existing.Price = price;
        existing.Condition = condition;
        existing.Category = category ?? Category.Other;
    }
    
    // This method handles the purchase of a listing.
    // Ensures the buyer is not the seller.
    // Marks the listing as sold, assigns the buyer,
    // and stores the transaction in both buyer and seller records.
    public void PurchaseListing( User buyer,ItemListing product)
    {
        Transaction purchase = new Transaction(buyer, product);
        if (purchase.ItemListing.Seller == buyer)
        {
            throw new Exception("Seller cannot buy their own items");
        }
        product.ListingStatus = ListingStatus.Sold;
        product.Buyer =  buyer;
        buyer.Purchases.Add(purchase);
        product.Seller.Sales.Add(purchase);
    }

    public void DeleteListing(ItemListing product, User seller)
    {
        Listings.Remove(product);
        seller.Items.Remove(product);
    }

    
    // This method creates and assigns a review to a completed listing.
    // Validates that the score is within the allowed range (1–6).
    // Also stores the review in the seller's review list for later average score calculations.

    public void LeaveReview(ItemListing product,int score, string? comment)
    {
        Review review = new Review(score, comment);
        review.Score = score;

        if (review.Score > 6 || review.Score <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(score));
        }
        review.Comment = comment ?? "no comment";
        product.Review = review;
        product.Seller.ReviewsReceived.Add(review);
    }

    public double CalculateReviewAverage(User user)
    {

        if (user.ReviewsReceived.Count == 0)
        {
            return 0;
        }
        var averageReviewScore = user.ReviewsReceived.Average(r => r.Score);
        
        return Math.Round(averageReviewScore, 2);
    }
    
    public List<ItemListing> GetAllAvailableListings()
    {
        return Listings
            .Where(l =>l.ListingStatus == ListingStatus.Available).ToList();
    }
    
    
    
    // // Retrieves a listing by its ID from available listings.
    public ItemListing? GetListingById(int id)
    {
        // where the input from the user matches the id. 
        ItemListing? productById = GetAllAvailableListings().FirstOrDefault(l => l.Id == id);
        return productById;
    }

    
    // Returns a list of listings where the title or description contains the given keyword.
    public List <ItemListing>? GetListingByKeyword(string title)
    {
        return GetAllAvailableListings().Where(l => l.Title.ToLower().Contains(title.ToLower()) || l.Description.ToLower().Contains(title.ToLower())).ToList();
    }

    public List<ItemListing>? GetListingByCategory(Category category)
    {
        return GetAllAvailableListings().Where(l => l.Category == category).ToList();
    }
}


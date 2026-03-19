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


    // This method creates a new listing. It creates a new list from ItemListing (description is optional). We check if a valid category was assigned, else give it Other.
    // The if statements checks for invalid input. We add a new instance of the listing and place is it Listings, we also assign the item to a sellers list. 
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

    // We want to find the product that we want to edit. Then we want to "create" the listing again. 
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
    
    // When a purchase is made, the transaction should be stored in both the seller and the buyers transaction list. 
    // We ensure the buyer is not the seller first and foremost. 
    // Then we say that the buyer == User buyer,
    // We add the purchase to the transaction list purchases
    // and vice versa add the transaction to the sales list. 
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

    
    // We need to connect the review with the review property of an ItemListing. 
    // Then we say that review.score is equal to the user input and the same for comment (? because its optional and can be null). 
    // To calculate the average score we also need to add the review to the list ReviewsReceived. 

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
        var averageReviewScore = user.ReviewsReceived.Select(l => l.Score).Sum() / user.ReviewsReceived.Count;
        
        return Math.Round(averageReviewScore, 2);
        /*return user.ReviewsReceived.Average(r => r.Score);*/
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


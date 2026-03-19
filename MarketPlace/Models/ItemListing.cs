namespace MarketPlace.Models;
using MarketPlace.Enums;

/// <summary>
/// This file contains the model class of an Item Listing. We set ListingStatus == available at initialization. 
/// </summary>
public class ItemListing
{
    public int Id { get; set; }
    static int _nextId = 1;
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; }
    public Condition Condition { get; set; }
    public User Seller { get; set; }
    public User Buyer { get; set; }
    
    public Review Review { get; set; }
    public ListingStatus ListingStatus { get; set; } =  ListingStatus.Available;
    

    
    // We ensure a seller is always connected to a listing by throwing an error if the value is null. 
    public ItemListing(string title, decimal price, Condition condition, User seller)
    {
        Title = title;
        Price = price;
        Condition = condition;
        Seller = seller ?? throw new ArgumentNullException(nameof(seller));
        Id = _nextId;
        _nextId++;
    }
}

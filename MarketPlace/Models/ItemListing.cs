namespace MarketPlace.Models;
using MarketPlace.Enums;

/// <summary>
/// Store listing title
// description -- should be required.
// price -- Should be required. 
// category -- can be blank
// condition - should be required. 
// seller - should be required. 
// listing status  - should be set to available be default at creation. 
/// </summary>
public class ItemListing
{
    public int Id { get; private set; }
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
    

    
    // We dont want anyone else to set the seller, but we also want it to be required. Therefore we say if seller is null, throw new exception. 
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

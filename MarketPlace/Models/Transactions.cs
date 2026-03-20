namespace MarketPlace.Models;


/// <summary>
/// This class represents a completed transaction. It connects a buyer to a specific listing.
/// The seller is not stored directly in this class, because a seller is already connected to an ItemListing.
/// </summary>
public class Transaction
{
    User _userBuyer;
    public ItemListing ItemListing { get;}
    public DateTime SaleTime { get;}

    public Transaction(User buyer, ItemListing itemListing)
    {
        _userBuyer = buyer;
        ItemListing = itemListing;
        SaleTime = DateTime.Now;
    }
}


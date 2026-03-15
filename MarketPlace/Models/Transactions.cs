namespace MarketPlace.Models;


// A transaction includes information about the product, seller and buyer. 

// the buyer will always be the current user. 
// Information about the seller is found in the item listing. 
// Information about the product is found in the product details.
// Information about the transaction should be stored in a transactions list. 
public class Transaction
{
    User _userBuyer;
    public ItemListing ItemListing { get;}

    public Transaction(User buyer, ItemListing itemListing)
    {
        _userBuyer = buyer;
        ItemListing = itemListing;
    }
}


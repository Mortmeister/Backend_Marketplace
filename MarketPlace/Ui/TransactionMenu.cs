using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;

public class TransactionMenu
{
    private MarketplaceService _marketplaceService { get; }
    
    public TransactionMenu(MarketplaceService marketplaceService)
    {
        _marketplaceService = marketplaceService;
    }


    public void HandleReview(ItemListing itemListing)
    {
        Console.WriteLine("Please leave a review");
        Console.WriteLine("Please leave a score 1-6");
        int score;
        while (true) 
        {
            // For now we will force a price. One could imagine it is possible to give away free stuff. 
            string input = Console.ReadLine();
            bool success = int.TryParse(input, out score);
            if (success && score > 0 && score <= 6)
            {
                break;
            }

            if (!success)
            {
                Console.WriteLine("Score must be a number");
            }

            if (success && score <= 0)
            {
                Console.WriteLine("A score must be greater than zero ");  
            }
            if (success &&  score >= 6)
            {
                Console.WriteLine("A score cannot be higher than 6 ");  
            }
         
        }
        Console.WriteLine("Please leave a comment (optional");
        string comment = Console.ReadLine();
        _marketplaceService.LeaveReview(itemListing, score, comment);
    }
   
    public void HandlePurchase(ItemListing itemListing, User user)
    {
        while (true)
        {
            Helpers.ShowPurchaseOptions();
            string option = Console.ReadLine();   
      
            switch (option)
            {
                case "1":
                {
                    _marketplaceService.PurchaseListing(user, itemListing);
                    HandleReview(itemListing);
                    return;
                }
                case "2":
                {
                    return;
                }
                default:
                    Helpers.InvalidOption();
                    break;
            }
        }
    }

    
    public void SeePurchases(User currentUser)
    {
        if (currentUser.Purchases?.Count == 0)
        {
            Console.WriteLine("No purchases yet.");
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            return;
        } 
      
        foreach (var product in currentUser.Purchases)
        {
            if (currentUser.Purchases != null)
            {
                Console.WriteLine($"Title: {product.ItemListing.Title}");
                Console.WriteLine($"Description: {product.ItemListing.Price}");
                Console.WriteLine($"Seller: {product.ItemListing.Seller.Username}");
                Console.WriteLine($"Buyer: {currentUser.Username}");
                Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
                Console.Write($"Review comment: {product.ItemListing.Review.Comment}");
            } 
        }
       
        Console.WriteLine("Press any key to continue");
        Console.ReadKey();
    }
    public void SeeSales(User currentUser)
    {
        foreach (var product in currentUser.Sales)
        {
            if (currentUser.Sales.Count != 0)
            {
                Console.WriteLine($"Title: {product.ItemListing.Title}");
                Console.WriteLine($"Description: {product.ItemListing.Buyer.Username}");
                Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
                Console.Write($"Review comment: {product.ItemListing.Review.Comment}");   
            }
        }

        if (currentUser.Sales.Count == 0)
        {
            Console.WriteLine("You haven't made any sales yet");
        }
      
        Console.WriteLine($"Average rating: {_marketplaceService.CalculateReviewAverage(currentUser)}");
        Console.WriteLine("Press any key to continue");
        Console.ReadKey();
    }
}


/*public void SeePurchases()
  {
     if (_currentUser.Purchases?.Count == 0)
     {
        Console.WriteLine("No purchases yet.");
        Console.WriteLine("Press any key to continue");
        Console.ReadKey();
        return;
     }

     foreach (var product in _currentUser.Purchases)
     {
        if (_currentUser.Purchases != null)
        {
           Console.WriteLine($"Title: {product.ItemListing.Title}");
           Console.WriteLine($"Description: {product.ItemListing.Price}");
           Console.WriteLine($"Seller: {product.ItemListing.Seller.Username}");
           Console.WriteLine($"Buyer: {_currentUser.Username}");
           Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
           Console.Write($"Review comment: {product.ItemListing.Review.Comment}");
        }
     }

     Console.WriteLine("Press any key to continue");
     Console.ReadKey();
  }
  public void SeeSales()
  {
     foreach (var product in _currentUser.Sales)
     {
        if (_currentUser.Sales.Count != 0)
        {
           Console.WriteLine($"Title: {product.ItemListing.Title}");
           Console.WriteLine($"Description: {product.ItemListing.Buyer.Username}");
           Console.WriteLine($"Review score: {product.ItemListing.Review.Score}");
           Console.Write($"Review comment: {product.ItemListing.Review.Comment}");
        }
     }

     if (_currentUser.Sales.Count == 0)
     {
        Console.WriteLine("You haven't made any sales yet");
     }

     Console.WriteLine($"Average rating: {_marketplaceService.CalculateReviewAverage(_currentUser)}");
     Console.WriteLine("Press any key to continue");
     Console.ReadKey();
  }*/
/*
public void HandleReview()
{
   Console.WriteLine("Please leave a review");
   Console.WriteLine("Please leave a score 1-6");
   int score;
   while (true)
   {
      // For now we will force a price. One could imagine it is possible to give away free stuff.
      string input = Console.ReadLine();
      bool success = int.TryParse(input, out score);
      if (success && score > 0 && score <= 6)
      {
         break;
      }

      if (!success)
      {
         Console.WriteLine("Score must be a number");
      }

      if (success && score <= 0)
      {
         Console.WriteLine("A score must be greater than zero ");
      }
      if (success &&  score >= 6)
      {
         Console.WriteLine("A score cannot be higher than 6 ");
      }

   }
   Console.WriteLine("Please leave a comment (optional");
   string comment = Console.ReadLine();
   _marketplaceService.LeaveReview(_currentListing, score, comment);
}

public void HandlePurchase(ItemListing itemListing)
{
   while (true)
   {
      ShowPurchaseOptions();
      string option = Console.ReadLine();

      switch (option)
      {
         case "1":
         {
            _marketplaceService.PurchaseListing(_currentUser, itemListing);
            HandleReview();
            return;
         }
         case "2":
         {
            return;
         }
         default:
            InvalidOption();
            break;
      }
   }
}
*/


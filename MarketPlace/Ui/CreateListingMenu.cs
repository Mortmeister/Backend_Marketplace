using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;

/// <summary>
/// CreateListingMenu handles console interaction for creating, editing, and deleting listings.
///
/// This class is responsible for collecting user input related to listings,
/// presenting selectable options (such as categories and conditions),
/// and passing the validated data to MarketplaceService.
/// </summary>

public class CreateListingMenu
{
   private MarketplaceService _marketplaceService { get; }
   
   // This method reads and validates a numeric menu selection within a given range.
   // Continues prompting the user until a valid input is provided.
   // This method is adapted from a solution in Arbeidskrav 2 (author: Craig Marais).
  public int GetValidChoice(int min, int max)
   {
      while (true)
      {
         if (int.TryParse(Console.ReadLine(), out int choice)
             && choice >= min && choice <= max)
         {
            return choice;
         }

         Console.Write("Invalid selection. Try again: ");
      }
   }

  
   
   // This converts an enum type into a list of its values for reuse, which we use for both conditions and categories. 
   List<T> HandleEnumToList<T>(){
    return Enum.GetValues(typeof(T)).Cast<T>().ToList();
   }
   
   Condition SelectConditions(){
      Console.WriteLine("Enter Condition: ");
      ShowConditions();
         var conditions = HandleEnumToList<Condition>();
         return conditions[GetValidChoice(1, conditions.Count)-1];
   }
   
   public Category SelectCategory(){
      Console.WriteLine("Enter Category: ");
      ShowCategories();
         var categories = HandleEnumToList<Category>();
         return categories[GetValidChoice(1, categories.Count)-1];
   }
   
   public void ShowCategories(){
      var categories = HandleEnumToList<Category>();
   
      int counter = 1;
      foreach (Category category in categories)
      {
         Console.WriteLine($"{counter}: {category}");
         counter++;
      }
   }
   
   
   public void ShowConditions(){
      var conditions = HandleEnumToList<Condition>();
   
      int counter = 1;
      foreach (Condition condition in conditions)
      {
         Console.WriteLine($"{counter}: {condition}");
         counter++;
      }
   }
   
   
   public void HandleCreateListing(User user)
   {
      
      Console.WriteLine("Create listing");
      Console.WriteLine("Enter Title: ");
      string title = "";
      title = Helpers.SetTitle(title);
      
      Console.WriteLine("Enter Description: ");
      string description = Console.ReadLine();
      
      Console.WriteLine("Enter Price: ");
      decimal price = 0;
      price = Helpers.SetPrice();
      _marketplaceService.CreateListing(title,description, price, SelectConditions(), SelectCategory(),user);
   }
   public void HandleEditListing(User user, ItemListing item)
   {
      
      Console.WriteLine("Edit listing");
      
      Console.WriteLine("Enter new Title: ");
      string title = item.Title;
      title = Helpers.SetTitle(title);
  
      
      Console.WriteLine("Enter new Description: ");
      string description = Console.ReadLine();
      
      Console.WriteLine("Enter new Price: ");
      decimal price = 0;
      price = Helpers.SetPrice();
      _marketplaceService.EditListing(title,description, price, SelectConditions(), SelectCategory(),item);
   }

   public void HandleDeleteListing(User user, ItemListing item)
   {
      _marketplaceService.DeleteListing(item, user);
   }
   
   public CreateListingMenu(MarketplaceService marketplaceService)
   {
      _marketplaceService = marketplaceService;
   }
}
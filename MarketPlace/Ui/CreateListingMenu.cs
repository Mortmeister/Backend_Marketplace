using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;

namespace MarketPlace.Ui;

public class CreateListingMenu
{
   private MarketplaceService _marketplaceService { get; }
   private AuthService  _authService { get; }
   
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
   
   //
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
      string title = Console.ReadLine();
      
      Console.WriteLine("Enter Description: ");
      string description = Console.ReadLine();
      
      Console.WriteLine("Enter Price: ");
      int price;
      while (true) 
      {
         // For now we will force a price. One could imagine it is possible to give away free stuff. 
         string input = Console.ReadLine();
         bool success = int.TryParse(input, out price);
         if (success && price > 0)
         {
            break;
         }

         if (!success)
         {
            Console.WriteLine("Price must be a number");
         }

         if (price <= 0)
         {
            Console.WriteLine("Price must be greater than zero ");  
         }
      }
      _marketplaceService.CreateListing(title,description, price, SelectConditions(), SelectCategory(),user);
   }
   public void HandleEditListing(User user, ItemListing item)
   {
      
      Console.WriteLine("Edit listing");
      Console.WriteLine("Enter new Title: ");
      string title = Console.ReadLine();
      
      Console.WriteLine("Enter new Description: ");
      string description = Console.ReadLine();
      
      Console.WriteLine("Enter new Price: ");
      int price;
      while (true) 
      {
         // For now we will force a price. One could imagine it is possible to give away free stuff. 
         string input = Console.ReadLine();
         bool success = int.TryParse(input, out price);
         if (success && price > 0)
         {
            break;
         }

         if (!success)
         {
            Console.WriteLine("Price must be a number");
         }

         if (price <= 0)
         {
            Console.WriteLine("Price must be greater than zero ");  
         }
      }
      _marketplaceService.EditListing(title,description, price, SelectConditions(), SelectCategory(),item);
   }
   
   public CreateListingMenu(MarketplaceService marketplaceService)
   {
      _marketplaceService = marketplaceService;
   }
}
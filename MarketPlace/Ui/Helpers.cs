using MarketPlace.Models;

namespace MarketPlace.Ui;

public static class Helpers
{
    
    public static void InvalidOption()
    {
        Console.WriteLine("Invalid option");
    }
    
    public static void ShowMenu()
    {
        Console.WriteLine("Please select an option");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Exit");
    }

    public static void ExitMessage()
    {
        Console.WriteLine($"Goodbye! We hope to see you again soon");
    }
    
    public static void ShowPurchaseOptions()
    {
        Console.WriteLine("Chose an option");
        Console.WriteLine("1. Purchase");
        Console.WriteLine("2. Go back");
      
    }
    public static void ShowEditOptions()
    {
        Console.WriteLine("Chose an option");
        Console.WriteLine("1. Edit a listing");
        Console.WriteLine("2. Remove listing");
        Console.WriteLine("3. Go back");
    }
    

    public static bool IsValidPrice(decimal price)
    {
        return price > 0;
    }
   public static string SetTitle(string title)
    {
        while (true)
        {
            title = Console.ReadLine();
            if (title.Length < 2 )
            {
                Console.WriteLine("Title must be  at least 2 characters long");
                continue;
            }
            if (!title.Any(char.IsLetter))
            {
                Console.WriteLine("Title must contain at least 1 character");
                continue;
            }
            return title;
        }
    }
    public static decimal setPrice()
    {
        while (true)
        {
            string input = Console.ReadLine();
            if(!decimal.TryParse(input, out decimal price))
            {
                Console.WriteLine("Price must be a number");
                continue;
            }

            if (!IsValidPrice(price))
            {
                Console.WriteLine("Price must be greater than zero ");  
                continue;
            }

            return price;
        }


    }

}
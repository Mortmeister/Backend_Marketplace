using MarketPlace.Models;

namespace MarketPlace.Ui;

/// <summary>

/// This file provides reusable helper methods for console input and UI utilities.
///
/// This class contains shared functionality such as password masking,
/// input validation, menu displays, and formatting of user input.
/// It helps avoid duplication across different UI menu classes.

/// </summary>

public static class Helpers
{

    // Reads a password from the console while masking input with '*' characters.
    // Supports backspace and ignores control characters.
    public static string ReadPassword()
    {
        string password = "";
        while (true)
        {
            // this hides the input
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            
            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b"); // erase last *
                continue;
            }
            
            if (char.IsControl(key.KeyChar))
            {
                continue;
            }
            
            password += key.KeyChar;
            Console.Write("*");
        }
    }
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
   
    public static decimal SetPrice()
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
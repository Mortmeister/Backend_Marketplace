using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;

namespace MarketPlace.Models;


/// <summary>
/// This file contains the model class for our Users. It contains properties for username and password with methods for validating input.
/// </summary>
public class User
{

    public string Username { get; }
    public string Password { get; }
    
    public static void ValidatePassword(string password)
    {
        bool hasNumber = password.Any(c => char.IsDigit(c));
        bool hasUpper = password.Any(c => char.IsUpper(c));
        
        if ( string.IsNullOrEmpty(password))
        {
            throw new ArgumentException("Password is required");
        }
        
        if(password.Length < 5 )
        {
            throw new ArgumentException("Password must be at least 5 characters long");
        }

        if (!hasNumber)
        {
            throw new ArgumentException("Password must contain at least one number");
        }

        if (!hasUpper)
        {
            throw new ArgumentException("Password must contain at least one uppercase");
        }
    }

    public static void ValidateUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            throw new ArgumentException("Username is required");
        }

        if (username.Length < 4)
        {
            throw new ArgumentException("Username must be at least 4 characters long");
        }
        if(username.Length > 20)
        {
            throw new ArgumentException("Username must be less than 20 characters");
        }
    }
    
    // I added validation inside the constructor to prevent invalid Users from being created in the first place.  
    public User(string username, string password)
    {
        ValidateUsername(username);
        ValidatePassword(password);
        Username = username;
        Password = password;
    }
    
    public List<ItemListing> Items { get; } = new List<ItemListing>();
    public List<Transaction> Purchases { get; } = new List<Transaction>();
    public List<Transaction> Sales { get; } = new List<Transaction>();
    public List<Review> ReviewsReceived { get; } = new List<Review>();
}
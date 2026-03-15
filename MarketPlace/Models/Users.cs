using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;

namespace MarketPlace.Models;


/// <summary> A user has a username, password, a list of items posted (if any), purchases and reviews on listings (if any)</summary>
// To increase readability I created methods for validating username and password. 
// I invoke them before the username and password are set to ensure they never exists in an invalid state. 
public class User
{

    public string Username { get; }
    public string Password { get; }
    
    //TODO assign more spesific exception types. 
    private void ValidatePassword(string password)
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

    private void ValidateUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            throw new ArgumentException("Username is required");
        }

        if (username.Length < 5)
        {
            throw new ArgumentException("Username must be at least 5 characters long");
        }
        if(username.Length > 20)
        {
            throw new ArgumentException("Username must be less than 20 characters");
        }
    }
    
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

// buyer and seller? 
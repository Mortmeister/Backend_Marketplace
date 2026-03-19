namespace MarketPlace.Logic;
using MarketPlace.Models;


/// <summary>
/// This file handles user authentication and registration.
///
/// AuthService is responsible for storing users, registering new accounts,
/// and verifying login credentials.
///
/// It ensures that usernames are unique and that only valid users
/// can log in.
/// </summary>

public class AuthService
{
    private List<User> userProfiles { get; } = new List<User>();
    
    public User RegisterUser(string username, string password)
    {
        
        foreach (var profile in userProfiles)
        {
            if (username == profile.Username)
            {
                throw new Exception("Username already in use");
            }
        }
        User newUser = new User(username, password);
        userProfiles.Add(newUser);
        return newUser; 
    }

    
    public User AuthenticateUser(string username, string password)
    {
        
        User authenticatedUser = userProfiles
            .FirstOrDefault(u=>u.Username == username && u.Password == password);
        
        if (authenticatedUser == null)
        {
            throw new Exception("Invalid username or password. Please try again or press enter to go back");
        }
        return authenticatedUser;
    }
}
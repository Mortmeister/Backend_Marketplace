namespace MarketPlace.Logic;
using MarketPlace.Models;


/// <summary>
// first of we need a list that will store our users. 


// Then we create a method for registering a new user. We check if the username already exists in our list,
// if it does it throws an error, but if the method survives the check a new user is added.


// Then we create the AuthenticateUser method, which searches through the list for a match in both  the password and username.
// FirstOrDefault "returns the first element of the sequence that satisfies a condition". 
// If the authenticated cant be found the username or password is invalid,
// but if we find a match then 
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
            throw new Exception("Invalid username or password");
        }
        return authenticatedUser;
    }
}
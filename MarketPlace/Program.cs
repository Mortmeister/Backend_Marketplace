using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;
using MarketPlace.Ui;

namespace MarketPlace;


// This is where we start up our program and show the main menu for the user. 
// First we create a new instance of the AuthService class. 
// We do the same with the menu and pass in authService so the MainMenu can use it without having to create it itself. 

// In simple terms: AuthService is responsible for creating new users and loggin them in. 
//  Program therefore first creates a new instance of AuthService so that this is possible to use in practice. 
// Then we need something that communicates with AuthService, which will be the main menu. 
// We do the same thing and create a new instance of the main menu with authService as an argument. These two can now 
// communicate. 
class Program
{
    static void Main(string[] args)
    {
        AuthService authService = new AuthService();
        MarketplaceService marketplaceService = new MarketplaceService();
        MainMenu menu = new MainMenu(authService, marketplaceService);
        
        User bob = authService.RegisterUser("testUser", "testPassword1");
        User Jane = authService.RegisterUser("Hahaha", "Test123");
        User morty = authService.RegisterUser("Morty", "Morty1");
        marketplaceService.CreateListing("testListing", "great product", 799, Condition.Good, Category.BooksAndMedia,bob);
        marketplaceService.CreateListing("testListing2", "ok product", 1004799, Condition.New, Category.ClothingAndAccessories,bob);
        marketplaceService.CreateListing("testListing3", "bad product", 9, Condition.Fair, Category.FurnitureAndHome,bob);
        marketplaceService.CreateListing("Keyword", "bad product", 9, Condition.Fair, Category.Electronics,bob);
        marketplaceService.CreateListing("Playstation", "bad product", 9, Condition.Fair, Category.Electronics,bob);
        marketplaceService.CreateListing("Xbox", "bad product", 9, Condition.Fair, Category.Electronics,bob);
        marketplaceService.CreateListing("Bicycle", "bad product", 9, Condition.Fair, Category.SportsAndOutdoor,bob);
        marketplaceService.CreateListing("Home theater", "bad product", 9, Condition.Fair, Category.Other,Jane);

        menu.Show(); // Hand control to MainMenu
    }
}



// Enums will contain Condition, Category and Listing status because these are constants.  
// Models will contain Users, Item listings, Reviews and Transactions. 
// The marketplace will be responsible for services authentification and marketplace actions.


// Auth: login and register
//   
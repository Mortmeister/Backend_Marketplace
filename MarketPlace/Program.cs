using MarketPlace.Enums;
using MarketPlace.Logic;
using MarketPlace.Models;
using MarketPlace.Ui;

namespace MarketPlace;


/// <summary>
/// Program is the entry point of the application.
///
/// It initializes the core services (AuthService and MarketplaceService)
/// and injects them into the MainMenu.
///
/// This allows MainMenu to interact with authentication and marketplace logic
/// without being responsible for creating those dependencies itself.
/// </summary>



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
       
        marketplaceService.CreateListing("Playstation 4", "An old playstation 4", 350, Condition.Fair, Category.Electronics,bob);
        marketplaceService.CreateListing("Xbox One", "Still works like a charm ", 2000, Condition.Fair, Category.Electronics,bob);
        marketplaceService.CreateListing("Bicycle", "Selling due to bad knees", 100, Condition.Fair, Category.SportsAndOutdoor,morty);
        marketplaceService.CreateListing("Home theater", "bad product", 9, Condition.Fair, Category.Other,Jane);

        menu.Show();
    }
}
# Marketplace Console Application

## Project Description

This is a console-based marketplace application where users can register, log in, and interact with listings.
Users can create listings, browse available listings, search and filter listings, purchase products,
and manage their own listings, purchases, and sales.

The system also includes a review functionality where buyers can leave a rating (1–6)
and an optional comment after completing a purchase. Sellers can view their completed sales along with an average
review score.

## Key Features
- 	User registration and login
-	Create, edit, and delete listings
-	Browse, search, and filter listings
-	Purchase items
-	Leave reviews after purchases (rating 1–6 + optional comment)
-	View personal purchases and sales
-	View average seller rating

## How to Build and Run


### Build and Run
- Clone or download the repository
- Navigate to the project directory in a terminal
- Run the following commands:

```bash
  dotnet build
  dotnet run
```
## Development Process

This project was developed using an iterative workflow with Git and GitHub.

- Tasks were planned and tracked using a Kanban board.
- Development was organized into feature branches.


Pull request descriptions and the Kanban board are available in the linked GitHub repository below.

- Github repository: https://github.com/Mortmeister/Backend_Marketplace
- Github Kanban board: https://github.com/users/Mortmeister/projects/9

## Design Decisions
My main goal was to avoid tightly nested and overly complicated code,
and to write code in line with DRY principles by avoiding duplication and creating reusable components.
This made it easier for me to debug, extend, and manage the program as it grew in size. Overall, I used OOP principles
to structure the application in a way that felt manageable at my current level.

### 1. Encapsulation

Classes such as User, ItemListing, and Transaction group related data and behavior together.
Properties are mostly publicly accessible, but important relationships (like the seller of a listing)
are enforced through the constructor.

Even though properties are publicly settable, I still use encapsulation at the object level by controlling
how objects are created. For example, an ItemListing requires a Seller to be provided in the constructor, which
ensures that a listing cannot exist without a valid owner. This helps maintain consistency in the data without
needing overly restrictive access modifiers.

### 2. Abstraction
Logic is separated into service classes such as MarketplaceService and AuthService,
which are responsible for the main operations in the system. UI logic is handled in menu classes like
MainMenu, ListingMenu, and TransactionMenu.

I separated logic to avoid having large methods that handle both user interaction and application rules.
By moving logic into services, the menus stay focused on input/output, while the services handle the actual operations.
This makes the code easier to read and manage, since responsibilities are clearly split.

### 3. Composition
Classes use other classes by receiving them as parameters instead of creating them inside the class.

For example, MainMenu receives MarketplaceService and AuthService through its constructor instead of creating
them itself.

I did this to avoid hardcoding dependencies inside classes. If each class creates everything it needs,
the code becomes harder to change and reuse. By passing dependencies in, I can reuse the same service in
multiple places and keep the structure more flexible.

### 4. Single Responsibility Principle
Each class has a clearly defined responsibility:
- MarketplaceService: handles listings, purchases, and reviews
- AuthService: handles authentication
- AuthMenu handles login/registration UI.
- TransactionMenu: handles purchase flow and reviews
- ListingMenu: handles listing-related UI
- CreateListingMenu: handles creating, editing and deleting listings UI.

Additionally:
- Helpers: contain reusable utility components

## Future improvements
- A better system for generating product IDs.
- A more seamless user flow.
- Spectre Console OR GUI for a better UX.
- Data persistence by integrating SQLite

# Notes on AI

During this project I’ve used AI as a learning tool to better understand C# concepts.
The prompts mainly revolved around organizing code, improving validation, error handling and user inputs.

AI was also used in some cases to explain an error message and help guide me in the right direction when I got stuck.
All suggestions were evaluated and adapted to fit my own implementation and skill level.

Code has never been directly copied unless explicitly stated.

- Prompt: CA TEXT +  “Please provide a suggestion for folder structure”

- Prompt: What are the terminal commands for connecting to a remote repository on Github from Rider?

- Prompt: “Please explain benefits of using Enums and provide a real life example of use ( but not in this project)”

- Prompt: “What is the best way to pass around methods between files? Is it okay to use constructors?”

- Prompt: I'm used to frontend where I can always easily check data by using console.logs. I find this difficult in C#, because it is very specific on where these calls can be made (usually in a main). Is there a simple way to test along the way?

- Prompt: “I have HandleSearch and HandleFilter methods which are voids that only print results. Generally speaking, is this a good design, or should they return a list instead so I can reuse the results?”

- Prompt: "I keep getting this error: Cannot convert expression type 'MarketPlace.Enums.Condition' to return type 'string'" How does on usually target an Enum value in a switch statement?"

- Prompt: Please explain this error message: "required member cannot be less visible or have a setter less visible than the containing type" when I have private set

- Prompt: Generally speaking when catching errors from a login attempt, is it best to have the try catch block in the main menu UI, or at the authService itself, and why?

- Prompt: “Is it necessary to use while loops for input validation if I already have validation methods that throw exceptions?”

- Prompt: “I’m going to refactor my codebase. Would it make sense to move logic like handling transactions and reviews into a separate TransactionMenu.cs instead of keeping it in the main menu?”

- Prompt: “What is the best way to handle invalid input so that the user can retry instead of the program continuing with an incorrect selection?”

- Prompt: “Is there a standard way of hiding password inputs in C#?”

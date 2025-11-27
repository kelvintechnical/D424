# EDGAJ Application - UML Class Diagram

This document contains the UML class diagram for the EDGAJ (Every Dollar Gets A Job) application, showing the object-oriented design including inheritance, polymorphism (strategy pattern), and encapsulation.

## Mermaid Class Diagram

```mermaid
classDiagram
    %% Inheritance Hierarchy
    class BaseEntity {
        <<abstract>>
        +int Id
        +DateTime CreatedAt
        +DateTime? UpdatedAt
    }
    
    class UserProfile {
        +string Name
        +string Email
        +RiskTolerance RiskTolerance
        +decimal InvestmentAmount
        +ICollection~Recommendation~ Recommendations
    }
    
    class Stock {
        +string TickerSymbol
        +string CompanyName
        +string Sector
        +decimal DividendYield
        +RiskLevel RiskLevel
        +string Description
        +ICollection~Recommendation~ Recommendations
    }
    
    class Recommendation {
        +int UserProfileId
        +int StockId
        +string Rationale
        +UserProfile UserProfile
        +Stock Stock
    }
    
    class SpendingProfile {
        +int UserProfileId
        +decimal DiningOut
        +decimal CoffeeShops
        +decimal GasTransportation
        +decimal Groceries
        +decimal Entertainment
        +decimal Shopping
        +decimal MonthlyExpenses
        +UserProfile UserProfile
    }
    
    %% Strategy Pattern (Polymorphism)
    class IRecommendationStrategy {
        <<interface>>
        +GetRecommendations(List~Stock~, UserProfile) List~Stock, string~
    }
    
    class ConservativeStrategy {
        +GetRecommendations(List~Stock~, UserProfile) List~Stock, string~
    }
    
    class ModerateStrategy {
        +GetRecommendations(List~Stock~, UserProfile) List~Stock, string~
    }
    
    class AggressiveStrategy {
        +GetRecommendations(List~Stock~, UserProfile) List~Stock, string~
    }
    
    %% Service Classes (Encapsulation)
    class AuthenticationService {
        -IConfiguration _configuration
        -bool _isAuthenticated
        -string _currentUsername
        +bool IsAuthenticated
        +string CurrentUsername
        +ValidateCredentials(string, string) bool
        +Logout() void
    }
    
    class UserProfileService {
        -ApplicationDbContext _context
        +GetAllProfilesAsync() Task~List~UserProfile~~
        +GetProfileByIdAsync(int) Task~UserProfile?~
        +CreateProfileAsync(UserProfile) Task~UserProfile~
        +UpdateProfileAsync(UserProfile) Task~UserProfile~
        +DeleteProfileAsync(int) Task~bool~
        +ValidateEmail(string) bool
    }
    
    class StockService {
        -ApplicationDbContext _context
        +GetAllStocksAsync() Task~List~Stock~~
        +SearchStocksAsync(string) Task~List~Stock~~
        +GetStockByTickerAsync(string) Task~Stock?~
        +TickerExistsAsync(string) Task~bool~
    }
    
    class RecommendationService {
        -ApplicationDbContext _context
        -StockService _stockService
        -Dictionary~RiskTolerance, IRecommendationStrategy~ _strategies
        +GenerateRecommendationsAsync(int) Task~List~Recommendation~~
        +GetRecommendationsByProfileAsync(int) Task~List~Recommendation~~
        +GetAllRecommendationsAsync() Task~List~Recommendation~~
    }
    
    class ReportService {
        -ApplicationDbContext _context
        +GeneratePdfReportAsync(int) Task~byte[]~
        +GenerateCsvReportAsync(int) Task~byte[]~
    }
    
    class ApplicationDbContext {
        +DbSet~UserProfile~ UserProfiles
        +DbSet~Stock~ Stocks
        +DbSet~Recommendation~ Recommendations
        +DbSet~SpendingProfile~ SpendingProfiles
        +OnModelCreating(ModelBuilder) void
    }
    
    %% Inheritance Relationships
    BaseEntity <|-- UserProfile : inherits
    BaseEntity <|-- Stock : inherits
    BaseEntity <|-- Recommendation : inherits
    BaseEntity <|-- SpendingProfile : inherits
    
    %% Strategy Pattern (Implementation)
    IRecommendationStrategy <|.. ConservativeStrategy : implements
    IRecommendationStrategy <|.. ModerateStrategy : implements
    IRecommendationStrategy <|.. AggressiveStrategy : implements
    
    %% Associations
    UserProfile "1" --> "*" Recommendation : has many
    Stock "1" --> "*" Recommendation : has many
    Recommendation --> UserProfile : belongs to
    Recommendation --> Stock : references
    SpendingProfile --> UserProfile : belongs to
    
    %% Dependencies
    RecommendationService ..> IRecommendationStrategy : uses
    RecommendationService --> StockService : depends on
    RecommendationService --> ApplicationDbContext : uses
    UserProfileService --> ApplicationDbContext : uses
    StockService --> ApplicationDbContext : uses
    ReportService --> ApplicationDbContext : uses
    AuthenticationService --> IConfiguration : uses
```

## How to Render This Diagram

### Option 1: GitHub
GitHub automatically renders Mermaid diagrams in Markdown files. Simply view this file on GitHub and the diagram will be displayed.

### Option 2: VS Code
Install the "Markdown Preview Mermaid Support" extension:
1. Open VS Code
2. Go to Extensions (Ctrl+Shift+X)
3. Search for "Markdown Preview Mermaid Support"
4. Install the extension
5. Open this file and use the Markdown preview (Ctrl+Shift+V)

### Option 3: Mermaid Live Editor
1. Go to https://mermaid.live
2. Copy the Mermaid code (everything between the ```mermaid and ``` markers)
3. Paste it into the editor
4. The diagram will render automatically
5. You can export as PNG, SVG, or PDF

### Option 4: Online Mermaid Renderers
- https://mermaid-js.github.io/mermaid-live-editor/
- https://mermaid.ink/ (for embedding in other documents)

## Diagram Legend

- **Inheritance** (`<|--`): Shows that classes inherit from BaseEntity
- **Implementation** (`<|..`): Shows that strategy classes implement the interface
- **Association** (`-->`): Shows relationships between entities (one-to-many, many-to-one)
- **Dependency** (`..>`): Shows that one class uses/depends on another

## Key OOP Principles Demonstrated

1. **Inheritance**: BaseEntity provides common properties (Id, CreatedAt, UpdatedAt) to all models
2. **Polymorphism**: Strategy pattern allows different recommendation algorithms to be swapped
3. **Encapsulation**: Service classes hide implementation details behind public methods
4. **Abstraction**: IRecommendationStrategy interface defines contract without implementation


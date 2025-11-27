# EDGAJ - Every Dollar Gets A Job

## WGU D424 Software Engineering Capstone Project

**Course**: D424 - Software Engineering Capstone
**Institution**: Western Governors University (WGU)
**Student**: Kelvin R. Tobias
**Program**: Bachelor of Science in Computer Science

## Project Purpose

This application was developed to fulfill the requirements of WGU's D424 Software Engineering Capstone course. The project demonstrates mastery of object-oriented programming principles, full-stack web development, database design, and software engineering best practices.

EDGAJ (Every Dollar Gets A Job) is a comprehensive Blazor Server application that provides personalized dividend stock recommendations based on users' financial profiles and risk tolerance. The application helps users make informed investment decisions by analyzing their spending habits, income, and investment goals to recommend suitable dividend-paying stocks.

### Why EDGAJ?

The name "Every Dollar Gets A Job" reflects the core philosophy of intentional financial planning - where every dollar in your budget serves a specific purpose. This application extends that philosophy to investing by:
- Analyzing user spending patterns to identify investable income
- Recommending dividend stocks aligned with user risk tolerance
- Tracking investment performance and dividend income
- Providing insights to optimize financial decisions

## Features

### Core Functionality
- **User Authentication** - Secure login and registration system
- **Personalized Stock Recommendations** - AI-driven recommendations based on user profiles
- **Dividend-First Dashboard** - Track dividend income and investment performance
- **Spending Insights** - Analyze spending patterns and financial health
- **Risk Assessment** - Conservative, Moderate, and Aggressive investment strategies
- **Portfolio Management** - Track and manage investment portfolios

### Investment Strategies
- **Conservative Strategy** - Focus on stable, high-dividend stocks with lower risk
- **Moderate Strategy** - Balanced approach between growth and dividends
- **Aggressive Strategy** - Higher risk tolerance with growth potential

### Reporting & Analytics
- **Financial Reports** - Generate comprehensive financial and investment reports
- **CSV Export** - Export data for further analysis
- **PDF Reports** - Professional report generation using QuestPDF
- **Spending Analysis** - Track and categorize expenses

## Technology Stack

### Framework & Runtime
- **.NET 9.0** - Latest .NET framework
- **Blazor Server** - Interactive web UI framework
- **C#** - Primary programming language

### Database & ORM
- **Entity Framework Core 9.0** - Object-relational mapping
- **SQL Server** - Database engine
- **Code-First Migrations** - Database schema management

### Libraries & Packages
- **CsvHelper** (v33.1.0) - CSV file parsing and generation
- **QuestPDF** (v2025.7.4) - PDF report generation
- **xUnit** (v2.9.3) - Unit testing framework
- **Moq** (v4.20.72) - Mocking framework for testing

## OOP Principles Demonstrated

### 1. Inheritance
- `BaseEntity` - Abstract base class providing common properties (Id, CreatedAt, UpdatedAt)
- All models (UserProfile, Stock, Recommendation, SpendingProfile) inherit from BaseEntity

### 2. Polymorphism
- **Strategy Pattern** - `IRecommendationStrategy` interface with three implementations:
  - `ConservativeStrategy`
  - `ModerateStrategy`
  - `AggressiveStrategy`
- Runtime algorithm selection based on user risk tolerance

### 3. Encapsulation
- Service classes hide implementation details:
  - `AuthenticationService`
  - `UserProfileService`
  - `StockService`
  - `RecommendationService`
  - `ReportService`

### 4. Abstraction
- Interface-driven design
- Clear separation of concerns
- Dependency injection throughout the application

## Project Structure

```
EDGAJ/
├── Components/          # Blazor components and pages
│   ├── Pages/          # Application pages
│   └── Layout/         # Layout components
├── Models/             # Domain models
│   ├── BaseEntity.cs
│   ├── UserProfile.cs
│   ├── Stock.cs
│   ├── Recommendation.cs
│   └── SpendingProfile.cs
├── Services/           # Business logic services
│   ├── Strategies/     # Recommendation strategies
│   ├── AuthenticationService.cs
│   ├── UserProfileService.cs
│   ├── StockService.cs
│   ├── RecommendationService.cs
│   └── ReportService.cs
├── Data/               # Database context and migrations
│   └── ApplicationDbContext.cs
├── wwwroot/            # Static files
├── docs/               # Documentation and UML diagrams
│   ├── ClassDiagram.md
│   └── ClassDiagram.puml
└── appsettings.json    # Configuration
```

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express edition is sufficient)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# extension

## Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/kelvintechnical/D424.git
cd D424
```

### 2. Configure Database Connection

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EDGAJ;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### 3. Apply Database Migrations

```bash
dotnet ef database update
```

This will:
- Create the database
- Apply all migrations
- Seed initial data (30 dividend stocks)

### 4. Build the Application

```bash
dotnet build
```

### 5. Run the Application

```bash
dotnet run
```

The application will be available at:
- `https://localhost:5001`
- `http://localhost:5000`

## Default Test Credentials

After seeding the database, you can use these test accounts:

- **Conservative Investor**
  - Email: `conservative@test.com`
  - Password: `Test123!`

- **Moderate Investor**
  - Email: `moderate@test.com`
  - Password: `Test123!`

- **Aggressive Investor**
  - Email: `aggressive@test.com`
  - Password: `Test123!`

## Features Overview

### Dashboard
- Personalized greeting and user statistics
- Quick access to recommendations
- Investment performance overview
- Spending insights visualization

### Stock Recommendations
- Filter by risk tolerance
- Sort by dividend yield, price, or sector
- Detailed stock information
- Real-time recommendation updates

### Spending Insights
- Monthly spending analysis
- Category-based breakdown
- Visual charts and graphs
- Budget tracking

### Reports
- Generate financial reports
- Export to CSV
- PDF report generation
- Historical data analysis

## Testing

Run unit tests with:

```bash
dotnet test
```

The project includes comprehensive unit tests for:
- Service layer logic
- Strategy implementations
- Data access layer
- Business rules validation

## Documentation

Additional documentation can be found in the `/docs` folder:
- **Class Diagrams** - UML diagrams showing the architecture (Mermaid and PlantUML formats)
- **ClassDiagram.md** - GitHub-friendly Mermaid diagram
- **ClassDiagram.puml** - Professional PlantUML diagram
- **README.md** - Documentation guide for viewing diagrams

## Database Design (WGU Requirements)

### Database Overview

The application uses **SQL Server** with **Entity Framework Core 9.0** for data persistence. The database follows a **Code-First** approach with migrations to manage schema changes.

**Database Name**: `EDGAJ`
**Connection**: Local SQL Server instance (LocalDB)
**Tables**: 4 main tables with relationships
**Seeded Data**: 30 dividend-paying stocks + 3 test user profiles

### Database Tables

#### 1. UserProfiles Table
Stores user account and financial information.

**Columns**:
- `Id` (int, Primary Key, Identity) - Unique user identifier
- `FullName` (nvarchar(100)) - User's full name
- `Email` (nvarchar(100), Unique) - Login email address
- `PasswordHash` (nvarchar(255)) - Hashed password (secure)
- `MonthlyIncome` (decimal(18,2)) - User's monthly income
- `MonthlyExpenses` (decimal(18,2)) - User's monthly expenses
- `RiskTolerance` (nvarchar(20)) - Conservative, Moderate, or Aggressive
- `InvestmentGoal` (nvarchar(200)) - User's investment objectives
- `CreatedAt` (datetime2) - Account creation timestamp
- `UpdatedAt` (datetime2) - Last update timestamp

**Relationships**:
- One-to-Many with Recommendations (One user can have many recommendations)
- One-to-Many with SpendingProfiles (One user can have many spending records)

#### 2. Stocks Table
Contains dividend-paying stock information.

**Columns**:
- `Id` (int, Primary Key, Identity) - Unique stock identifier
- `Symbol` (nvarchar(10), Unique) - Stock ticker symbol (e.g., "JNJ")
- `CompanyName` (nvarchar(200)) - Full company name
- `Sector` (nvarchar(50)) - Industry sector (Healthcare, Technology, etc.)
- `CurrentPrice` (decimal(18,2)) - Current stock price
- `DividendYield` (decimal(5,2)) - Annual dividend yield percentage
- `DividendPerShare` (decimal(18,2)) - Dividend amount per share
- `PaymentFrequency` (nvarchar(20)) - Quarterly, Monthly, Annual
- `MarketCap` (decimal(18,2)) - Market capitalization
- `PERatio` (decimal(18,2), Nullable) - Price-to-Earnings ratio
- `CreatedAt` (datetime2) - Record creation timestamp
- `UpdatedAt` (datetime2) - Last update timestamp

**Relationships**:
- One-to-Many with Recommendations (One stock can be in many recommendations)

**Seeded Data**: 30 stocks including:
- Dividend Aristocrats (25+ years of dividend increases)
- High-yield REITs
- Blue-chip companies
- Sector diversification (Healthcare, Technology, Consumer Goods, Real Estate, etc.)

#### 3. Recommendations Table
Stores personalized stock recommendations for users.

**Columns**:
- `Id` (int, Primary Key, Identity) - Unique recommendation identifier
- `UserProfileId` (int, Foreign Key) - References UserProfiles.Id
- `StockId` (int, Foreign Key) - References Stocks.Id
- `RecommendationReason` (nvarchar(500)) - Algorithm-generated explanation
- `ConfidenceScore` (decimal(5,2)) - Recommendation strength (0-100)
- `RecommendedShares` (int) - Suggested number of shares to purchase
- `EstimatedAnnualDividend` (decimal(18,2)) - Projected annual dividend income
- `CreatedAt` (datetime2) - Recommendation creation timestamp
- `UpdatedAt` (datetime2) - Last update timestamp

**Relationships**:
- Many-to-One with UserProfiles (FK: UserProfileId)
- Many-to-One with Stocks (FK: StockId)

**Business Logic**:
- Generated using Strategy Pattern (Conservative, Moderate, Aggressive)
- Confidence score based on user's risk tolerance and stock characteristics
- Recommended shares calculated from available investment funds

#### 4. SpendingProfiles Table
Tracks user spending patterns and categories.

**Columns**:
- `Id` (int, Primary Key, Identity) - Unique spending record identifier
- `UserProfileId` (int, Foreign Key) - References UserProfiles.Id
- `Category` (nvarchar(50)) - Spending category (Housing, Food, Transportation, etc.)
- `Amount` (decimal(18,2)) - Spending amount
- `Date` (datetime2) - Transaction date
- `Description` (nvarchar(200), Nullable) - Optional description
- `CreatedAt` (datetime2) - Record creation timestamp
- `UpdatedAt` (datetime2) - Last update timestamp

**Relationships**:
- Many-to-One with UserProfiles (FK: UserProfileId)

**Categories Tracked**:
- Housing (Rent/Mortgage)
- Food & Dining
- Transportation
- Utilities
- Entertainment
- Healthcare
- Savings & Investments
- Debt Payments
- Other

### Database Relationships Diagram

```
UserProfiles (1) ────────────────── (*) Recommendations
     │                                         │
     │                                         │
     │                                         │
     │                                    Stocks (*)
     │
     │
     └────────────────── (*) SpendingProfiles
```

### Entity Relationships

1. **One-to-Many**: UserProfiles → Recommendations
   - One user can have multiple stock recommendations
   - Cascade delete: Deleting a user removes their recommendations

2. **One-to-Many**: Stocks → Recommendations
   - One stock can appear in many user recommendations
   - No cascade delete: Deleting a stock does NOT delete recommendations

3. **One-to-Many**: UserProfiles → SpendingProfiles
   - One user can have multiple spending records
   - Cascade delete: Deleting a user removes their spending history

### Database Indexes

The database includes indexes for optimal query performance:
- `UserProfiles.Email` - Unique index for login queries
- `Stocks.Symbol` - Unique index for stock lookups
- `Recommendations.UserProfileId` - Foreign key index
- `Recommendations.StockId` - Foreign key index
- `SpendingProfiles.UserProfileId` - Foreign key index

### Data Integrity

**Primary Keys**: Auto-incrementing integers for all tables
**Foreign Keys**: Enforced referential integrity
**Unique Constraints**: Email addresses and stock symbols
**Check Constraints**:
- RiskTolerance must be 'Conservative', 'Moderate', or 'Aggressive'
- MonthlyIncome and MonthlyExpenses must be >= 0
- DividendYield must be between 0 and 100

### Seeded Test Data

**3 Test User Accounts**:
1. Conservative Investor (Email: conservative@test.com)
   - Monthly Income: $5,000
   - Monthly Expenses: $3,500
   - Risk Tolerance: Conservative

2. Moderate Investor (Email: moderate@test.com)
   - Monthly Income: $7,500
   - Monthly Expenses: $4,800
   - Risk Tolerance: Moderate

3. Aggressive Investor (Email: aggressive@test.com)
   - Monthly Income: $10,000
   - Monthly Expenses: $6,200
   - Risk Tolerance: Aggressive

**30 Dividend Stocks** (Sample):
- Johnson & Johnson (JNJ) - Healthcare, 2.7% yield
- Procter & Gamble (PG) - Consumer Goods, 2.5% yield
- Coca-Cola (KO) - Beverages, 3.1% yield
- Realty Income (O) - REIT, 5.8% yield
- AT&T (T) - Telecommunications, 6.2% yield
- 25+ additional dividend-paying stocks across various sectors

### Database Migrations

The project uses Entity Framework Core migrations to manage database schema:

**Migration Commands**:
```bash
# Create a new migration
dotnet ef migrations add MigrationName

# Update database to latest migration
dotnet ef database update

# Remove last migration (if not applied)
dotnet ef migrations remove

# Generate SQL script from migrations
dotnet ef migrations script
```

**Existing Migrations**:
1. `InitialCreate` - Creates all tables and relationships
2. `SeedStockData` - Seeds 30 dividend stocks
3. `SeedUserData` - Seeds test user accounts

### SQL Server Configuration

**Minimum Requirements**:
- SQL Server 2016 or later
- SQL Server Express (free) is sufficient
- LocalDB included with Visual Studio

**Connection String** (appsettings.json):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EDGAJ;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Production Considerations**:
- Use environment variables for connection strings
- Enable SSL/TLS for database connections
- Implement database backups
- Use read replicas for scalability
- Enable query logging and monitoring

### How This Meets WGU Requirements

This database design demonstrates:
1. **Normalization** - 3rd Normal Form (3NF) with no data redundancy
2. **Referential Integrity** - Foreign keys enforce data consistency
3. **Entity Relationships** - One-to-Many relationships properly implemented
4. **Data Types** - Appropriate types for each column (decimal for money, datetime2 for timestamps)
5. **Constraints** - Primary keys, foreign keys, unique constraints, and check constraints
6. **Indexes** - Performance optimization through strategic indexing
7. **Migrations** - Version control for database schema changes
8. **Seeded Data** - Sample data for testing and demonstration
9. **Security** - Password hashing, parameterized queries (via EF Core)
10. **Scalability** - Design supports growth in users, stocks, and transactions

## Mobile Responsive

The application is fully responsive and works on:
- Desktop browsers
- Tablets
- Mobile devices

## Security Features

- Secure password hashing
- Session management
- Authentication middleware
- Input validation
- SQL injection prevention through EF Core

## Future Enhancements

- Real-time stock price updates via API
- Portfolio performance tracking
- Email notifications for dividend dates
- Advanced charting and analytics
- Social features (sharing recommendations)
- Integration with brokerage accounts

## Contributing

This is an academic project for WGU course D424. Contributions are welcome for educational purposes.

## License

This project is created for educational purposes as part of the WGU Computer Science program.

## Contact

**Developer**: Kelvin R. Tobias
**GitHub**: [kelvintechnical](https://github.com/kelvintechnical)
**Repository**: [D424](https://github.com/kelvintechnical/D424)

## Acknowledgments

- Western Governors University (WGU)
- D424 Course - Software Engineering Capstone
- .NET and Blazor communities
- Open-source contributors

---

**Note**: This application is designed for educational purposes and should not be used as financial advice. Always consult with a qualified financial advisor before making investment decisions.

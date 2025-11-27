using Microsoft.EntityFrameworkCore;
using EDGAJ.Models;

namespace EDGAJ.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<SpendingProfile> SpendingProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<Recommendation>()
            .HasOne(r => r.UserProfile)
            .WithMany(u => u.Recommendations)
            .HasForeignKey(r => r.UserProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recommendation>()
            .HasOne(r => r.Stock)
            .WithMany(s => s.Recommendations)
            .HasForeignKey(r => r.StockId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SpendingProfile>()
            .HasOne(s => s.UserProfile)
            .WithMany()
            .HasForeignKey(s => s.UserProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed data for stocks
        SeedStocks(modelBuilder);
    }

    private void SeedStocks(ModelBuilder modelBuilder)
    {
        var stocks = new List<Stock>
        {
            // Conservative stocks (Low risk)
            new Stock { Id = 1, TickerSymbol = "JNJ", CompanyName = "Johnson & Johnson", Sector = "Healthcare", DividendYield = 3.2m, RiskLevel = RiskLevel.Low, Description = "Healthcare giant with consistent dividend payments and strong financial stability." },
            new Stock { Id = 2, TickerSymbol = "KO", CompanyName = "The Coca-Cola Company", Sector = "Consumer Staples", DividendYield = 3.1m, RiskLevel = RiskLevel.Low, Description = "Global beverage leader with a long history of dividend increases." },
            new Stock { Id = 3, TickerSymbol = "DUK", CompanyName = "Duke Energy", Sector = "Utilities", DividendYield = 4.2m, RiskLevel = RiskLevel.Low, Description = "Regulated utility providing stable dividends and consistent returns." },
            new Stock { Id = 4, TickerSymbol = "PG", CompanyName = "Procter & Gamble", Sector = "Consumer Staples", DividendYield = 2.5m, RiskLevel = RiskLevel.Low, Description = "Consumer goods company with reliable dividend payments." },
            new Stock { Id = 5, TickerSymbol = "WMT", CompanyName = "Walmart Inc.", Sector = "Consumer Staples", DividendYield = 1.4m, RiskLevel = RiskLevel.Low, Description = "Retail giant with steady dividend growth." },
            new Stock { Id = 6, TickerSymbol = "PEP", CompanyName = "PepsiCo Inc.", Sector = "Consumer Staples", DividendYield = 3.0m, RiskLevel = RiskLevel.Low, Description = "Food and beverage company with strong dividend history." },
            new Stock { Id = 7, TickerSymbol = "SO", CompanyName = "Southern Company", Sector = "Utilities", DividendYield = 4.0m, RiskLevel = RiskLevel.Low, Description = "Electric utility with consistent dividend payments." },
            new Stock { Id = 8, TickerSymbol = "XOM", CompanyName = "Exxon Mobil Corporation", Sector = "Energy", DividendYield = 3.5m, RiskLevel = RiskLevel.Low, Description = "Energy company with long dividend history." },
            new Stock { Id = 9, TickerSymbol = "T", CompanyName = "AT&T Inc.", Sector = "Telecommunications", DividendYield = 6.5m, RiskLevel = RiskLevel.Low, Description = "Telecommunications company with high dividend yield." },
            new Stock { Id = 10, TickerSymbol = "VZ", CompanyName = "Verizon Communications", Sector = "Telecommunications", DividendYield = 6.8m, RiskLevel = RiskLevel.Low, Description = "Telecom provider offering attractive dividend yield." },

            // Moderate stocks (Medium risk)
            new Stock { Id = 11, TickerSymbol = "MSFT", CompanyName = "Microsoft Corporation", Sector = "Technology", DividendYield = 0.7m, RiskLevel = RiskLevel.Medium, Description = "Technology leader with growing dividend payments and strong growth potential." },
            new Stock { Id = 12, TickerSymbol = "AAPL", CompanyName = "Apple Inc.", Sector = "Technology", DividendYield = 0.5m, RiskLevel = RiskLevel.Medium, Description = "Tech giant with increasing dividend and massive cash reserves." },
            new Stock { Id = 13, TickerSymbol = "V", CompanyName = "Visa Inc.", Sector = "Financial Services", DividendYield = 0.8m, RiskLevel = RiskLevel.Medium, Description = "Payment processing leader with consistent dividend growth." },
            new Stock { Id = 14, TickerSymbol = "MA", CompanyName = "Mastercard Incorporated", Sector = "Financial Services", DividendYield = 0.6m, RiskLevel = RiskLevel.Medium, Description = "Payment technology company with strong fundamentals." },
            new Stock { Id = 15, TickerSymbol = "JPM", CompanyName = "JPMorgan Chase & Co.", Sector = "Financial Services", DividendYield = 2.3m, RiskLevel = RiskLevel.Medium, Description = "Leading bank with solid dividend payments." },
            new Stock { Id = 16, TickerSymbol = "BAC", CompanyName = "Bank of America", Sector = "Financial Services", DividendYield = 2.8m, RiskLevel = RiskLevel.Medium, Description = "Major bank with improving dividend yield." },
            new Stock { Id = 17, TickerSymbol = "DIS", CompanyName = "The Walt Disney Company", Sector = "Entertainment", DividendYield = 0.3m, RiskLevel = RiskLevel.Medium, Description = "Entertainment conglomerate with growth potential." },
            new Stock { Id = 18, TickerSymbol = "NKE", CompanyName = "Nike Inc.", Sector = "Consumer Discretionary", DividendYield = 1.5m, RiskLevel = RiskLevel.Medium, Description = "Athletic apparel leader with dividend growth." },
            new Stock { Id = 19, TickerSymbol = "HD", CompanyName = "The Home Depot Inc.", Sector = "Retail", DividendYield = 2.4m, RiskLevel = RiskLevel.Medium, Description = "Home improvement retailer with consistent dividends." },
            new Stock { Id = 20, TickerSymbol = "MCD", CompanyName = "McDonald's Corporation", Sector = "Consumer Discretionary", DividendYield = 2.3m, RiskLevel = RiskLevel.Medium, Description = "Fast food leader with reliable dividend payments." },

            // Aggressive stocks (High risk, higher yield)
            new Stock { Id = 21, TickerSymbol = "QCOM", CompanyName = "Qualcomm Incorporated", Sector = "Technology", DividendYield = 2.1m, RiskLevel = RiskLevel.High, Description = "Semiconductor company with higher volatility but strong dividend." },
            new Stock { Id = 22, TickerSymbol = "ABBV", CompanyName = "AbbVie Inc.", Sector = "Healthcare", DividendYield = 4.2m, RiskLevel = RiskLevel.High, Description = "Pharmaceutical company with high dividend yield and growth potential." },
            new Stock { Id = 23, TickerSymbol = "IBM", CompanyName = "International Business Machines", Sector = "Technology", DividendYield = 4.5m, RiskLevel = RiskLevel.High, Description = "Tech company with high dividend yield and transformation potential." },
            new Stock { Id = 24, TickerSymbol = "CVX", CompanyName = "Chevron Corporation", Sector = "Energy", DividendYield = 4.1m, RiskLevel = RiskLevel.High, Description = "Energy company with high yield but sector volatility." },
            new Stock { Id = 25, TickerSymbol = "MO", CompanyName = "Altria Group Inc.", Sector = "Consumer Staples", DividendYield = 8.5m, RiskLevel = RiskLevel.High, Description = "Tobacco company with very high dividend yield." },
            new Stock { Id = 26, TickerSymbol = "PM", CompanyName = "Philip Morris International", Sector = "Consumer Staples", DividendYield = 5.2m, RiskLevel = RiskLevel.High, Description = "Tobacco company with high dividend yield." },
            new Stock { Id = 27, TickerSymbol = "BP", CompanyName = "BP p.l.c.", Sector = "Energy", DividendYield = 4.8m, RiskLevel = RiskLevel.High, Description = "Energy company with attractive dividend yield." },
            new Stock { Id = 28, TickerSymbol = "VZ", CompanyName = "Verizon Communications", Sector = "Telecommunications", DividendYield = 6.8m, RiskLevel = RiskLevel.High, Description = "Telecom with high yield but competitive pressures." },
            new Stock { Id = 29, TickerSymbol = "F", CompanyName = "Ford Motor Company", Sector = "Automotive", DividendYield = 4.9m, RiskLevel = RiskLevel.High, Description = "Automotive company with high dividend yield and sector challenges." },
            new Stock { Id = 30, TickerSymbol = "GM", CompanyName = "General Motors Company", Sector = "Automotive", DividendYield = 1.0m, RiskLevel = RiskLevel.High, Description = "Automotive manufacturer with growth and transformation focus." }
        };

        foreach (var stock in stocks)
        {
            stock.CreatedAt = DateTime.UtcNow;
            modelBuilder.Entity<Stock>().HasData(stock);
        }
    }
}


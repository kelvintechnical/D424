using EDGAJ.Data;
using EDGAJ.Models;
using Microsoft.EntityFrameworkCore;

namespace EDGAJ.Services;

/// <summary>
/// Stock service demonstrating encapsulation.
/// Business logic for stock operations is encapsulated here.
/// </summary>
public class StockService
{
    private readonly ApplicationDbContext _context;

    public StockService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Stock>> GetAllStocksAsync()
    {
        return await _context.Stocks
            .OrderBy(s => s.CompanyName)
            .ToListAsync();
    }

    public async Task<List<Stock>> SearchStocksAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllStocksAsync();

        var term = searchTerm.ToLower().Trim();
        return await _context.Stocks
            .Where(s => s.TickerSymbol.ToLower().Contains(term) ||
                       s.CompanyName.ToLower().Contains(term))
            .OrderBy(s => s.CompanyName)
            .ToListAsync();
    }

    public async Task<Stock?> GetStockByTickerAsync(string ticker)
    {
        return await _context.Stocks
            .FirstOrDefaultAsync(s => s.TickerSymbol.ToUpper() == ticker.ToUpper());
    }

    public async Task<bool> TickerExistsAsync(string ticker)
    {
        return await _context.Stocks
            .AnyAsync(s => s.TickerSymbol.ToUpper() == ticker.ToUpper());
    }
}


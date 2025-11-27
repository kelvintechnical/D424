using EDGAJ.Data;
using EDGAJ.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text;

namespace EDGAJ.Services;

/// <summary>
/// Report service demonstrating encapsulation.
/// Handles PDF and CSV export functionality.
/// </summary>
public class ReportService
{
    private readonly ApplicationDbContext _context;

    public ReportService(ApplicationDbContext context)
    {
        _context = context;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GeneratePdfReportAsync(int userProfileId)
    {
        var profile = await _context.UserProfiles
            .Include(p => p.Recommendations)
            .ThenInclude(r => r.Stock)
            .FirstOrDefaultAsync(p => p.Id == userProfileId);

        if (profile == null)
            throw new ArgumentException("User profile not found", nameof(userProfileId));

        var recommendations = profile.Recommendations.OrderByDescending(r => r.CreatedAt).ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header()
                    .Text("EDGAJ - Dividend Stock Recommendations")
                    .SemiBold().FontSize(20).FontColor(Colors.Blue.Darken2);

                page.Content()
                    .PaddingVertical(1, Unit.Centimetre)
                    .Column(column =>
                    {
                        column.Spacing(20);

                        column.Item().Text($"Report for: {profile.Name}");
                        column.Item().Text($"Email: {profile.Email}");
                        column.Item().Text($"Risk Tolerance: {profile.RiskTolerance}");
                        column.Item().Text($"Investment Amount: ${profile.InvestmentAmount:N2}");
                        column.Item().Text($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                        column.Item().PaddingTop(10).Text("Recommendations:").SemiBold().FontSize(16);

                        foreach (var rec in recommendations)
                        {
                            column.Item().PaddingTop(5).Column(recColumn =>
                            {
                                recColumn.Item().Text($"{rec.Stock.TickerSymbol} - {rec.Stock.CompanyName}").SemiBold();
                                recColumn.Item().Text($"Sector: {rec.Stock.Sector}");
                                recColumn.Item().Text($"Dividend Yield: {rec.Stock.DividendYield:F2}%");
                                recColumn.Item().Text($"Rationale: {rec.Rationale}");
                                recColumn.Item().PaddingBottom(10);
                            });
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateCsvReportAsync(int userProfileId)
    {
        var profile = await _context.UserProfiles
            .Include(p => p.Recommendations)
            .ThenInclude(r => r.Stock)
            .FirstOrDefaultAsync(p => p.Id == userProfileId);

        if (profile == null)
            throw new ArgumentException("User profile not found", nameof(userProfileId));

        var recommendations = profile.Recommendations.OrderByDescending(r => r.CreatedAt).ToList();

        var csv = new StringBuilder();
        csv.AppendLine("EDGAJ - Dividend Stock Recommendations");
        csv.AppendLine($"Report for: {profile.Name}");
        csv.AppendLine($"Email: {profile.Email}");
        csv.AppendLine($"Risk Tolerance: {profile.RiskTolerance}");
        csv.AppendLine($"Investment Amount: ${profile.InvestmentAmount:N2}");
        csv.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        csv.AppendLine();
        csv.AppendLine("Ticker,Company Name,Sector,Dividend Yield (%),Rationale");

        foreach (var rec in recommendations)
        {
            csv.AppendLine($"{rec.Stock.TickerSymbol},\"{rec.Stock.CompanyName}\",{rec.Stock.Sector},{rec.Stock.DividendYield:F2},\"{rec.Rationale}\"");
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }
}


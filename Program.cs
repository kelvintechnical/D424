using EDGAJ.Components;
using EDGAJ.Data;
using EDGAJ.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure Entity Framework with SQL Server LocalDB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=(localdb)\\mssqllocaldb;Database=EDGAJ;Trusted_Connection=True;MultipleActiveResultSets=true"));

// Register services (demonstrates dependency injection)
// Use Singleton for AuthenticationService to maintain state across requests
builder.Services.AddSingleton<AuthenticationService>();
builder.Services.AddScoped<UserProfileService>();
builder.Services.AddScoped<StockService>();
builder.Services.AddScoped<ConservativeStrategy>();
builder.Services.AddScoped<ModerateStrategy>();
builder.Services.AddScoped<AggressiveStrategy>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddScoped<ReportService>();

// Add session support for authentication
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Ensure database is created and seeded
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

app.Run();

using Microsoft.Extensions.Configuration;

namespace EDGAJ.Services;

/// <summary>
/// Authentication service demonstrating encapsulation.
/// Business logic is hidden behind public methods.
/// </summary>
public class AuthenticationService
{
    private readonly IConfiguration _configuration;
    private bool _isAuthenticated = false;
    private string? _currentUsername;

    public AuthenticationService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool IsAuthenticated => _isAuthenticated;
    public string? CurrentUsername => _currentUsername;

    /// <summary>
    /// Validates user credentials against configuration.
    /// </summary>
    public bool ValidateCredentials(string username, string password)
    {
        var validUsername = _configuration["Authentication:Username"] ?? "test";
        var validPassword = _configuration["Authentication:Password"] ?? "test";

        if (username == validUsername && password == validPassword)
        {
            _isAuthenticated = true;
            _currentUsername = username;
            return true;
        }

        return false;
    }

    public void Logout()
    {
        _isAuthenticated = false;
        _currentUsername = null;
    }
}


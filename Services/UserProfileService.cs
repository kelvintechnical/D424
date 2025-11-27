using EDGAJ.Data;
using EDGAJ.Models;
using Microsoft.EntityFrameworkCore;

namespace EDGAJ.Services;

/// <summary>
/// User profile service demonstrating encapsulation.
/// Business logic for profile management is encapsulated here.
/// </summary>
public class UserProfileService
{
    private readonly ApplicationDbContext _context;

    public UserProfileService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserProfile>> GetAllProfilesAsync()
    {
        return await _context.UserProfiles
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<UserProfile?> GetProfileByIdAsync(int id)
    {
        return await _context.UserProfiles
            .Include(p => p.Recommendations)
            .ThenInclude(r => r.Stock)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<UserProfile> CreateProfileAsync(UserProfile profile)
    {
        profile.CreatedAt = DateTime.UtcNow;
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync();
        return profile;
    }

    public async Task<UserProfile> UpdateProfileAsync(UserProfile profile)
    {
        profile.UpdatedAt = DateTime.UtcNow;
        _context.UserProfiles.Update(profile);
        await _context.SaveChangesAsync();
        return profile;
    }

    public async Task<bool> DeleteProfileAsync(int id)
    {
        var profile = await _context.UserProfiles.FindAsync(id);
        if (profile == null)
            return false;

        _context.UserProfiles.Remove(profile);
        await _context.SaveChangesAsync();
        return true;
    }

    public bool ValidateEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}


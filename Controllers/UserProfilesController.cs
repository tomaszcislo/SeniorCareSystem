using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Models;


namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserProfilesController : ControllerBase
{
    private readonly AppDbContext _db;

    public UserProfilesController(AppDbContext db)
    {
        _db = db;
    }

    // Tymczasowy userId (dopóki nie ma logowania)
    private int GetUserId() => 1;

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = GetUserId();

        var profile = await _db.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
            return NotFound();

        return Ok(profile);
    }

    [HttpPost("update")]
    public async Task<IActionResult> Update(UserProfile updated)
    {
        var userId = GetUserId();

        var profile = await _db.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        // Jeśli profil nie istnieje — tworzymy nowy
        if (profile == null)
        {
            updated.UserId = userId;
            await _db.UserProfiles.AddAsync(updated);
            await _db.SaveChangesAsync();
            return Ok(updated);
        }

        // Aktualizacja istniejącego profilu
        profile.FullName = updated.FullName;
        profile.Age = updated.Age;
        profile.Address = updated.Address;
        profile.PhoneNumber = updated.PhoneNumber;
        profile.Email = updated.Email;
        profile.EmergencyContactName = updated.EmergencyContactName;
        profile.EmergencyContactPhone = updated.EmergencyContactPhone;

        await _db.SaveChangesAsync();

        return Ok(profile);
    }
}

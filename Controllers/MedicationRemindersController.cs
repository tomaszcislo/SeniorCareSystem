using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicationRemindersController : ControllerBase
{
    private readonly AppDbContext _db;

    public MedicationRemindersController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => 1;

    [HttpPost("create")]
    public async Task<IActionResult> Create(MedicationReminder model)
    {
        model.UserId = GetUserId();
        model.ReminderTime = DateTime.SpecifyKind(model.ReminderTime, DateTimeKind.Utc);

        _db.MedicationReminders.Add(model);
        await _db.SaveChangesAsync();

        return Ok(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var reminders = await _db.MedicationReminders
            .Where(r => r.UserId == userId)
            .ToListAsync();

        return Ok(reminders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var reminder = await _db.MedicationReminders
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reminder == null)
            return NotFound();

        return Ok(reminder);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, MedicationReminder updated)
    {
        var userId = GetUserId();

        var reminder = await _db.MedicationReminders
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reminder == null)
            return NotFound();

        reminder.MedicineName = updated.MedicineName;
        reminder.Dosage = updated.Dosage;
        reminder.ReminderTime = DateTime.SpecifyKind(updated.ReminderTime, DateTimeKind.Utc);
        reminder.Notes = updated.Notes;

        await _db.SaveChangesAsync();

        return Ok(reminder);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var reminder = await _db.MedicationReminders
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (reminder == null)
            return NotFound();

        _db.MedicationReminders.Remove(reminder);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Reminder {id} deleted" });
    }
}

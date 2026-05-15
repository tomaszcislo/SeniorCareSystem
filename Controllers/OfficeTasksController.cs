using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Models;


namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfficeTasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public OfficeTasksController(AppDbContext db)
    {
        _db = db;
    }

    // Tymczasowy userId (dopóki nie ma logowania)
    private int GetUserId() => 1;

    [HttpPost("create")]
    public async Task<IActionResult> Create(OfficeTask task)
    {
        var userId = GetUserId();

        task.UserId = userId;

        await _db.OfficeTasks.AddAsync(task);
        await _db.SaveChangesAsync();

        return Ok(task);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var tasks = await _db.OfficeTasks
            .Where(t => t.UserId == userId)
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var task = await _db.OfficeTasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return NotFound();

        return Ok(task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, OfficeTask updated)
    {
        var userId = GetUserId();

        var task = await _db.OfficeTasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return NotFound();

        task.TaskName = updated.TaskName;
        task.Description = updated.Description;

        await _db.SaveChangesAsync();

        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var task = await _db.OfficeTasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
            return NotFound();

        _db.OfficeTasks.Remove(task);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Task {id} deleted" });
    }
}

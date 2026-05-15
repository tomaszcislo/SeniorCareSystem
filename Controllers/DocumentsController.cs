using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DocumentsController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => 1;

    [HttpPost("create")]
    public async Task<IActionResult> Create(Document model)
    {
        model.UserId = GetUserId();
        model.IssueDate = DateTime.SpecifyKind(model.IssueDate, DateTimeKind.Utc);

        _db.Documents.Add(model);
        await _db.SaveChangesAsync();

        return Ok(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var docs = await _db.Documents
            .Where(d => d.UserId == userId)
            .ToListAsync();

        return Ok(docs);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var doc = await _db.Documents
            .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

        if (doc == null)
            return NotFound();

        _db.Documents.Remove(doc);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Document {id} deleted" });
    }
}

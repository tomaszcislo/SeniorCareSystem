using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransportController : ControllerBase
{
    private readonly AppDbContext _db;

    public TransportController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => 1;

    [HttpPost("create")]
    public async Task<IActionResult> Create(TransportRequest model)
    {
        model.UserId = GetUserId();
        model.PickupTime = DateTime.SpecifyKind(model.PickupTime, DateTimeKind.Utc);

        _db.TransportRequests.Add(model);
        await _db.SaveChangesAsync();

        return Ok(model);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var requests = await _db.TransportRequests
            .Where(r => r.UserId == userId)
            .ToListAsync();

        return Ok(requests);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var request = await _db.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (request == null)
            return NotFound();

        return Ok(request);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TransportRequest updated)
    {
        var userId = GetUserId();

        var request = await _db.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (request == null)
            return NotFound();

        request.AddressFrom = updated.AddressFrom;
        request.AddressTo = updated.AddressTo;
        request.PickupTime = DateTime.SpecifyKind(updated.PickupTime, DateTimeKind.Utc);

        await _db.SaveChangesAsync();

        return Ok(request);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var request = await _db.TransportRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

        if (request == null)
            return NotFound();

        _db.TransportRequests.Remove(request);
        await _db.SaveChangesAsync();

        return Ok(new { message = $"Transport request {id} deleted" });
    }
}

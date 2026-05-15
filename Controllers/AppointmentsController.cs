using Dapper;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly DatabaseService _db;

    public AppointmentsController(DatabaseService db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        using var conn = _db.CreateConnection();
        var result = await conn.QueryAsync<Appointment>("SELECT * FROM \"Appointments\"");
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        using var conn = _db.CreateConnection();
        var result = await conn.QueryFirstOrDefaultAsync<Appointment>(
            "SELECT * FROM \"Appointments\" WHERE \"Id\" = @Id",
            new { Id = id });

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create(Appointment model)
    {
        using var conn = _db.CreateConnection();

        // 🔥 Wymuszenie UTC
        model.Date = DateTime.SpecifyKind(model.Date, DateTimeKind.Utc);

        var sql = @"
        INSERT INTO ""Appointments"" (""FullName"", ""Doctor"", ""Date"", ""UserId"")
        VALUES (@FullName, @Doctor, @Date, @UserId)
        RETURNING ""Id"";";

        var id = await conn.ExecuteScalarAsync<int>(sql, model);
        model.Id = id;

        return Ok(model);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Appointment model)
    {
        using var conn = _db.CreateConnection();

        var sql = @"
            UPDATE ""Appointments""
            SET ""FullName"" = @FullName,
                ""Doctor"" = @Doctor,
                ""Date"" = @Date,
                ""UserId"" = @UserId
            WHERE ""Id"" = @Id";

        var rows = await conn.ExecuteAsync(sql, new
        {
            model.FullName,
            model.Doctor,
            model.Date,
            model.UserId,
            Id = id
        });

        if (rows == 0)
            return NotFound();

        return Ok("Updated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var conn = _db.CreateConnection();

        var sql = @"DELETE FROM ""Appointments"" WHERE ""Id"" = @Id";

        var rows = await conn.ExecuteAsync(sql, new { Id = id });

        if (rows == 0)
            return NotFound();

        return Ok("Deleted");
    }
}

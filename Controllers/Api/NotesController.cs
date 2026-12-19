using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPersonalJournal.Data;

namespace MyPersonalJournal.Controllers.Api;

[ApiController]
[Route("api/notes")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly JournalDbContext _db;

    public NotesController(JournalDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetNotes()
    {
        var notes = await _db.JournalEntries
            .OrderByDescending(e => e.EntryDate)
            .Select(e => new
            {
                e.Id,
                e.Title,
                e.Content,
                e.EntryDate,
                e.ImagePath
            })
            .ToListAsync();

        return Ok(notes);
    }
}

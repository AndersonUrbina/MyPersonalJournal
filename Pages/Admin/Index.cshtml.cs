using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyPersonalJournal.Data;
using MyPersonalJournal.Models;

namespace MyPersonalJournal.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly JournalDbContext _db;

    public IndexModel(JournalDbContext db) => _db = db;

    public int EntryCount { get; private set; }
    public JournalEntry? LatestEntry { get; private set; }

    public async Task OnGetAsync()
    {
        EntryCount = await _db.JournalEntries.CountAsync();
        LatestEntry = await _db.JournalEntries
            .OrderByDescending(e => e.EntryDate)
            .FirstOrDefaultAsync();
    }
}

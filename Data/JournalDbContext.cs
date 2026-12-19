using Microsoft.EntityFrameworkCore;
using MyPersonalJournal.Models;

namespace MyPersonalJournal.Data;

public class JournalDbContext : DbContext
{
    public JournalDbContext(DbContextOptions<JournalDbContext> options) : base(options) { }

    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyPersonalJournal.Data;
using MyPersonalJournal.Models;

namespace MyPersonalJournal.Controllers;

[Authorize]
public class JournalController : Controller
{
    private readonly JournalDbContext _db;
    private readonly IWebHostEnvironment _environment;

    public JournalController(JournalDbContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    public async Task<IActionResult> Index()
    {
        var entries = await _db.JournalEntries
            .OrderByDescending(e => e.EntryDate)
            .ThenByDescending(e => e.Id)
            .ToListAsync();
        ViewBag.SiteName = _environment.ApplicationName;
        ViewBag.ShowWritingPrompt = bool.TryParse(
            HttpContext.RequestServices.GetRequiredService<IConfiguration>()["FeatureFlags:ShowWritingPrompt"],
            out var enabled) && enabled;
        return View(entries);
    }

    public async Task<IActionResult> Details(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id);
        return entry == null ? NotFound() : View(entry);
    }

    [HttpGet]
    public IActionResult Create() => View(new JournalEntryFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(JournalEntryFormModel model)
    {
        ValidateImage(model.Image);
        if (!ModelState.IsValid) return View(model);

        var entry = new JournalEntry
        {
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            EntryDate = model.EntryDate
        };

        entry.ImagePath = await SaveImage(model.Image);
        _db.JournalEntries.Add(entry);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id);
        if (entry == null) return NotFound();

        return View(new JournalEntryFormModel
        {
            Id = entry.Id,
            Title = entry.Title,
            Content = entry.Content,
            EntryDate = entry.EntryDate,
            ExistingImagePath = entry.ImagePath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, JournalEntryFormModel model)
    {
        if (id != model.Id) return BadRequest();

        ValidateImage(model.Image);
        if (!ModelState.IsValid)
        {
            model.ExistingImagePath = await _db.JournalEntries
                .Where(e => e.Id == id).Select(e => e.ImagePath).FirstOrDefaultAsync();
            return View(model);
        }

        var entry = await _db.JournalEntries.FindAsync(id);
        if (entry == null) return NotFound();

        entry.Title = model.Title.Trim();
        entry.Content = model.Content.Trim();
        entry.EntryDate = model.EntryDate;

        if (model.Image != null && model.Image.Length > 0)
        {
            DeleteImage(entry.ImagePath);
            entry.ImagePath = await SaveImage(model.Image);
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id);
        return entry == null ? NotFound() : View(entry);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entry = await _db.JournalEntries.FindAsync(id);
        if (entry == null) return NotFound();

        DeleteImage(entry.ImagePath);
        _db.JournalEntries.Remove(entry);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private void ValidateImage(IFormFile? image)
    {
        if (image == null || image.Length == 0) return;

        if (image.Length >= 2 * 1024 * 1024)
            ModelState.AddModelError(nameof(JournalEntryFormModel.Image), "Image must be smaller than 2 MB.");

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            ModelState.AddModelError(nameof(JournalEntryFormModel.Image), "Only JPG and PNG images are allowed.");

        if (image.Length > 0)
        {
            using var stream = image.OpenReadStream();
            Span<byte> header = stackalloc byte[8];
            var read = stream.Read(header);
            var isJpeg = read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            var isPng = read == 8 &&
                header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;

            if (!isJpeg && !isPng)
                ModelState.AddModelError(nameof(JournalEntryFormModel.Image), "The uploaded file does not appear to be a valid JPG or PNG image.");
        }
    }


    private async Task<string?> SaveImage(IFormFile? image)
    {
        if (image == null || image.Length == 0)
            return null;

        try
        {
            var webRoot = _environment.WebRootPath;

            if (string.IsNullOrEmpty(webRoot))
            {
                webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
            }

            var uploadFolder = Path.Combine(webRoot, "uploads");

            Directory.CreateDirectory(uploadFolder);

            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            await using (var stream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None))
            {
                await image.CopyToAsync(stream);
            }

            return $"/uploads/{fileName}";
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"Image saving failed: {ex.Message}", ex);
        }
    }


    private void DeleteImage(string? imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath)) return;

        var fileName = Path.GetFileName(imagePath);
        var fullPath = Path.Combine(_environment.WebRootPath, "uploads", fileName);
        if (System.IO.File.Exists(fullPath))
            System.IO.File.Delete(fullPath);
    }
}

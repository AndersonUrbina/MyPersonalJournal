using System.ComponentModel.DataAnnotations;

namespace MyPersonalJournal.Models;

public class JournalEntryFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Please write something in your entry.")]
    [StringLength(5000)]
    [Display(Name = "Your entry")]
    public string Content { get; set; } = "";

    [DataType(DataType.Date)]
    [Display(Name = "Date written")]
    public DateTime EntryDate { get; set; } = DateTime.Today;

    public IFormFile? Image { get; set; }

    public string? ExistingImagePath { get; set; }
}

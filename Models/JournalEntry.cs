using System.ComponentModel.DataAnnotations;

namespace MyPersonalJournal.Models;

public class JournalEntry
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Please write something in your entry.")]
    [StringLength(5000)]
    [Display(Name = "Your entry")]
    public string Content { get; set; } = "";

    [Display(Name = "Date written")]
    [DataType(DataType.Date)]
    public DateTime EntryDate { get; set; } = DateTime.Today;

    public string? ImagePath { get; set; }
}

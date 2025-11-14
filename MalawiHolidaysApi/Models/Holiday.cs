using System.ComponentModel.DataAnnotations;

namespace MalawiHolidaysApi.Models;

public enum HolidayType
{
    Permanent,
    Temporary
}

public class Holiday
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public HolidayType Type { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    // For holidays like Christmas that occur every year on the same date
    public bool IsRecurring { get; set; }
    
    // For recurring holidays: the month (1-12)
    public int? RecurringMonth { get; set; }
    
    // For recurring holidays: the day (1-31)
    public int? RecurringDay { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

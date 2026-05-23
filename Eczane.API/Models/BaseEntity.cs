namespace Eczane.API.Models;

public class BaseEntity
{
    public int Id { get; set; }

    // İster 11: Kim, ne zaman ekledi/güncelledi?
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
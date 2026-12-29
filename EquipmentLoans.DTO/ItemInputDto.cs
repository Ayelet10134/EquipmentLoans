using System.ComponentModel.DataAnnotations;

namespace EquipmentLoans.DTO;

// What Angular SENDS to the server (add / edit form)
public class ItemInputDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2-100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Serial number is required")]
    [StringLength(50)]
    public string SerialNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a category")]
    public int CategoryId { get; set; }

    public DateOnly PurchaseDate { get; set; }

    [Required]
    [RegularExpression("Available|InRepair|Retired", ErrorMessage = "Invalid status")]
    public string Status { get; set; } = "Available";

    [StringLength(500)]
    public string? Description { get; set; }
}
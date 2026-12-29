namespace EquipmentLoans.DTO;

// What the server SENDS to Angular
public class ItemDto
{
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;   // not in Items table - comes from Category
    public DateOnly PurchaseDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
}
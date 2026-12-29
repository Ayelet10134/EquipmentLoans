namespace EquipmentLoans.DTO;

public class LoanDto
{
    public int LoanId { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;      // from Item
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;    // from Member
    public DateOnly LoanDate { get; set; }
    public DateOnly DueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }                 // null = still open
}
using System.ComponentModel.DataAnnotations;

namespace EquipmentLoans.DTO;

public class LoanInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Please choose an item")]
    public int ItemId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a member")]
    public int MemberId { get; set; }

    public DateOnly DueDate { get; set; }
}
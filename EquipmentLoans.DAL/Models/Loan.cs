using System;
using System.Collections.Generic;

namespace EquipmentLoans.DAL.Models;

public partial class Loan
{
    public int LoanId { get; set; }

    public int ItemId { get; set; }

    public int MemberId { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly DueDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public virtual Item Item { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}

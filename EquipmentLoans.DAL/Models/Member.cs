using System;
using System.Collections.Generic;

namespace EquipmentLoans.DAL.Models;

public partial class Member
{
    public int MemberId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public DateOnly JoinDate { get; set; }

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

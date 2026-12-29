using System;
using System.Collections.Generic;

namespace EquipmentLoans.DAL.Models;

public partial class Item
{
    public int ItemId { get; set; }

    public string Name { get; set; } = null!;

    public string SerialNumber { get; set; } = null!;

    public int CategoryId { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();
}

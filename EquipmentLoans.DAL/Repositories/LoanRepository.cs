using EquipmentLoans.DAL.Data;
using EquipmentLoans.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentLoans.DAL.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly EquipmentLoansContext _context;

    public LoanRepository(EquipmentLoansContext context)
    {
        _context = context;
    }

    public async Task<List<Loan>> GetAllAsync()
    {
        return await _context.Loans
            .Include(l => l.Item)              // item name in the same query
            .Include(l => l.Member)            // member name in the same query
            .OrderByDescending(l => l.LoanDate)
            .ToListAsync();
    }

    public async Task<Loan?> GetByIdAsync(int id)
    {
        return await _context.Loans.FirstOrDefaultAsync(l => l.LoanId == id);
    }

    public async Task<Loan> AddAsync(Loan loan)
    {
        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        // a new Loan is not connected to lazy loading - load related data explicitly
        await _context.Entry(loan).Reference(l => l.Item).LoadAsync();
        await _context.Entry(loan).Reference(l => l.Member).LoadAsync();
        return loan;
    }

    public async Task UpdateAsync(Loan loan)
    {
        _context.Loans.Update(loan);
        await _context.SaveChangesAsync();
    }

    // Rule 4: is there an OPEN loan (not returned yet) for this item?
    public async Task<bool> IsItemOnLoanAsync(int itemId)
    {
        return await _context.Loans
            .AnyAsync(l => l.ItemId == itemId && l.ReturnDate == null);
    }

    // Rule 5: how many OPEN loans does this member have?
    public async Task<int> CountOpenLoansAsync(int memberId)
    {
        return await _context.Loans
            .CountAsync(l => l.MemberId == memberId && l.ReturnDate == null);
    }

    // Rule 6: does this member have an OPEN loan whose due date already passed?
    public async Task<bool> HasOverdueLoanAsync(int memberId, DateOnly today)
    {
        return await _context.Loans
            .AnyAsync(l => l.MemberId == memberId && l.ReturnDate == null && l.DueDate < today);
    }
}

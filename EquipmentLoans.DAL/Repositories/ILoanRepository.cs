using EquipmentLoans.DAL.Models;

namespace EquipmentLoans.DAL.Repositories;

public interface ILoanRepository
{
    Task<List<Loan>> GetAllAsync();
    Task<Loan?> GetByIdAsync(int id);
    Task<Loan> AddAsync(Loan loan);
    Task UpdateAsync(Loan loan);

    // queries for the business rules
    Task<bool> IsItemOnLoanAsync(int itemId);
    Task<int> CountOpenLoansAsync(int memberId);
    Task<bool> HasOverdueLoanAsync(int memberId, DateOnly today);
}
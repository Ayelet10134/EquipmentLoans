using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public interface ILoanService
{
    Task<List<LoanDto>> GetAllAsync();
    Task<LoanDto> CreateLoanAsync(LoanInputDto dto);
    Task<bool> ReturnLoanAsync(int loanId);
}

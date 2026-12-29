using EquipmentLoans.DAL.Models;
using EquipmentLoans.DAL.Repositories;
using EquipmentLoans.DTO;
using Microsoft.EntityFrameworkCore;

namespace EquipmentLoans.BLL.Services;

public class LoanService : ILoanService
{
    private const int MaxOpenLoans = 3;     // business rule numbers in ONE place
    private const int MaxLoanDays = 14;

    private readonly ILoanRepository _loanRepository;
    private readonly IItemRepository _itemRepository;
    private readonly IMemberRepository _memberRepository;

    // DI - this service works with THREE repositories (three entities)
    public LoanService(ILoanRepository loanRepository,
                       IItemRepository itemRepository,
                       IMemberRepository memberRepository)
    {
        _loanRepository = loanRepository;
        _itemRepository = itemRepository;
        _memberRepository = memberRepository;
    }

    public async Task<List<LoanDto>> GetAllAsync()
    {
        var loans = await _loanRepository.GetAllAsync();
        return loans.Select(ToDto).ToList();
    }

    // ===== the main business task =====
    public async Task<LoanDto> CreateLoanAsync(LoanInputDto dto)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        // 1. the member exists
        var member = await _memberRepository.GetByIdAsync(dto.MemberId);
        if (member == null)
            throw new BusinessException($"Member {dto.MemberId} does not exist");

        // 2. the item exists
        var item = await _itemRepository.GetByIdAsync(dto.ItemId);
        if (item == null)
            throw new BusinessException($"Item {dto.ItemId} does not exist");

        // 3. the item is available (not in repair / retired)
        if (item.Status != "Available")
            throw new BusinessException($"'{item.Name}' cannot be loaned (status: {item.Status})");

        // 4. the item is not on loan right now
        if (await _loanRepository.IsItemOnLoanAsync(dto.ItemId))
            throw new BusinessException($"'{item.Name}' is already on loan");

        // 5. the member has less than 3 open loans
        if (await _loanRepository.CountOpenLoansAsync(dto.MemberId) >= MaxOpenLoans)
            throw new BusinessException($"{member.FullName} already has {MaxOpenLoans} open loans");

        // 6. the member has no overdue loan
        if (await _loanRepository.HasOverdueLoanAsync(dto.MemberId, today))
            throw new BusinessException($"{member.FullName} has an overdue loan and must return it first");

        // 7. the due date is between tomorrow and 14 days from today
        if (dto.DueDate <= today || dto.DueDate > today.AddDays(MaxLoanDays))
            throw new BusinessException($"Due date must be between tomorrow and {MaxLoanDays} days from today");

        // all checks passed - only NOW we save
        var loan = new Loan
        {
            ItemId = dto.ItemId,
            MemberId = dto.MemberId,
            LoanDate = today,            // set by the server, not by the client
            DueDate = dto.DueDate
        };
        try
        {
            await _loanRepository.AddAsync(loan);
        }
        catch (DbUpdateException)
        {
            throw new BusinessException($"'{item.Name}' was just loaned by someone else");
        }
        return ToDto(loan);
    }

    public async Task<bool> ReturnLoanAsync(int loanId)
    {
        var loan = await _loanRepository.GetByIdAsync(loanId);
        if (loan == null)
            return false;                                // controller will return 404

        if (loan.ReturnDate != null)
            throw new BusinessException("This loan was already returned");

        loan.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
        await _loanRepository.UpdateAsync(loan);
        return true;
    }

    private static LoanDto ToDto(Loan loan)
    {
        return new LoanDto
        {
            LoanId = loan.LoanId,
            ItemId = loan.ItemId,
            ItemName = loan.Item.Name,             // from Item
            MemberId = loan.MemberId,
            MemberName = loan.Member.FullName,     // from Member
            LoanDate = loan.LoanDate,
            DueDate = loan.DueDate,
            ReturnDate = loan.ReturnDate
        };
    }
}

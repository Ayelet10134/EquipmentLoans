using EquipmentLoans.DAL.Data;
using EquipmentLoans.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentLoans.DAL.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly EquipmentLoansContext _context;

    public MemberRepository(EquipmentLoansContext context)
    {
        _context = context;
    }

    public async Task<List<Member>> GetAllAsync()
    {
        return await _context.Members
            .OrderBy(m => m.FullName)
            .ToListAsync();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await _context.Members.FirstOrDefaultAsync(m => m.MemberId == id);
    }
}
using EquipmentLoans.DAL.Models;

namespace EquipmentLoans.DAL.Repositories;

public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
}

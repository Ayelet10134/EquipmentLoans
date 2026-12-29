using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public interface IMemberService
{
    Task<List<MemberDto>> GetAllAsync();
}

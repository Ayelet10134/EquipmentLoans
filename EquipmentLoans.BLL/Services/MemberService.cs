using EquipmentLoans.DAL.Repositories;
using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<List<MemberDto>> GetAllAsync()
    {
        var members = await _memberRepository.GetAllAsync();

        return members.Select(m => new MemberDto
        {
            MemberId = m.MemberId,
            FullName = m.FullName,
            Email = m.Email
        }).ToList();
    }
}
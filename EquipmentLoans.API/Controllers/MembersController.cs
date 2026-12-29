using EquipmentLoans.BLL.Services;
using EquipmentLoans.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoans.API.Controllers;

[ApiController]
[Route("api/[controller]")]          // -> api/members
public class MembersController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    // GET api/members
    [HttpGet]
    public async Task<ActionResult<List<MemberDto>>> GetAll()
    {
        return Ok(await _memberService.GetAllAsync());
    }
}
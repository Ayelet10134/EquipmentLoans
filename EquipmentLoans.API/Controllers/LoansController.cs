using EquipmentLoans.BLL;
using EquipmentLoans.BLL.Services;
using EquipmentLoans.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoans.API.Controllers;

[ApiController]
[Route("api/[controller]")]          // -> api/loans
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    // GET api/loans
    [HttpGet]
    public async Task<ActionResult<List<LoanDto>>> GetAll()
    {
        return Ok(await _loanService.GetAllAsync());
    }

    // POST api/loans
    [HttpPost]
    public async Task<ActionResult<LoanDto>> Create(LoanInputDto dto)
    {
        try
        {
            var created = await _loanService.CreateLoanAsync(dto);
            return Created($"api/loans/{created.LoanId}", created);      // 201
        }
        catch (BusinessException ex)
        {
            return BadRequest(ex.Message);                                // 400
        }
    }

    // PUT api/loans/2/return
    [HttpPut("{id}/return")]
    public async Task<IActionResult> Return(int id)
    {
        try
        {
            var returned = await _loanService.ReturnLoanAsync(id);
            if (!returned)
                return NotFound($"Loan {id} not found");                  // 404

            return NoContent();                                           // 204
        }
        catch (BusinessException ex)
        {
            return BadRequest(ex.Message);                                // 400
        }
    }
}

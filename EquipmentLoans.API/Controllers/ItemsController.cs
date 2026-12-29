using EquipmentLoans.BLL;
using EquipmentLoans.BLL.Services;
using EquipmentLoans.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoans.API.Controllers;

[ApiController]
[Route("api/[controller]")]          // -> api/items
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)   // DI - the controller only knows the BLL
    {
        _itemService = itemService;
    }

    // GET api/items
    [HttpGet]
    public async Task<ActionResult<List<ItemDto>>> GetAll()
    {
        var items = await _itemService.GetAllAsync();
        return Ok(items);                                         // 200
    }

    // GET api/items/3
    [HttpGet("{id}")]
    public async Task<ActionResult<ItemDto>> GetById(int id)
    {
        var item = await _itemService.GetByIdAsync(id);
        if (item == null)
            return NotFound($"Item {id} not found");              // 404

        return Ok(item);                                          // 200
    }

    // POST api/items
    [HttpPost]
    public async Task<ActionResult<ItemDto>> Create(ItemInputDto dto)
    {
        try
        {
            var created = await _itemService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.ItemId }, created);   // 201
        }
        catch (BusinessException ex)
        {
            return BadRequest(ex.Message);                        // 400
        }
    }

    // PUT api/items/3
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ItemInputDto dto)
    {
        try
        {
            var updated = await _itemService.UpdateAsync(id, dto);
            if (!updated)
                return NotFound($"Item {id} not found");          // 404

            return NoContent();                                   // 204
        }
        catch (BusinessException ex)
        {
            return BadRequest(ex.Message);                        // 400
        }
    }

    // DELETE api/items/3
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _itemService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Item {id} not found");          // 404

            return NoContent();                                   // 204
        }
        catch (BusinessException ex)
        {
            return BadRequest(ex.Message);                        // 400
        }
    }
}
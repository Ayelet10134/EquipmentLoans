using EquipmentLoans.BLL.Services;
using EquipmentLoans.DTO;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentLoans.API.Controllers;

[ApiController]
[Route("api/[controller]")]          // -> api/categories
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET api/categories
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        return Ok(await _categoryService.GetAllAsync());
    }
}
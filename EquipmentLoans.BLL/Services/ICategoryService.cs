using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync();
}
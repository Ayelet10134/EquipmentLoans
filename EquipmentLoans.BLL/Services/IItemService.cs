using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public interface IItemService
{
    Task<List<ItemDto>> GetAllAsync();
    Task<ItemDto?> GetByIdAsync(int id);
    Task<ItemDto> CreateAsync(ItemInputDto dto);
    Task<bool> UpdateAsync(int id, ItemInputDto dto);
    Task<bool> DeleteAsync(int id);
}
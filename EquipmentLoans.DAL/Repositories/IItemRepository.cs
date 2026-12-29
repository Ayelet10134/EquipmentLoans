using EquipmentLoans.DAL.Models;

namespace EquipmentLoans.DAL.Repositories;

public interface IItemRepository
{
    Task<List<Item>> GetAllAsync();
    Task<Item?> GetByIdAsync(int id);
    Task<Item> AddAsync(Item item);
    Task UpdateAsync(Item item);
    Task DeleteAsync(Item item);

    // new - needed by the business rules in the BLL
    Task<bool> SerialNumberExistsAsync(string serialNumber, int excludeItemId);
    Task<bool> HasLoansAsync(int itemId);
}

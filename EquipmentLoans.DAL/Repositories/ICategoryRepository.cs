using EquipmentLoans.DAL.Models;

namespace EquipmentLoans.DAL.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<bool> ExistsAsync(int categoryId);
}
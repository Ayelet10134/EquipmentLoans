using EquipmentLoans.DAL.Data;
using EquipmentLoans.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentLoans.DAL.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly EquipmentLoansContext _context;

    public CategoryRepository(EquipmentLoansContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _context.Categories
            .OrderBy(c => c.Name)          // sorted A-Z for the dropdown
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int categoryId)
    {
        return await _context.Categories.AnyAsync(c => c.CategoryId == categoryId);
    }
}
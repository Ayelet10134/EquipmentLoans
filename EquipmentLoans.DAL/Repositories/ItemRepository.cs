using EquipmentLoans.DAL.Data;
using EquipmentLoans.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentLoans.DAL.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly EquipmentLoansContext _context;

    public ItemRepository(EquipmentLoansContext context)
    {
        _context = context;
    }

    public async Task<List<Item>> GetAllAsync()
    {
        return await _context.Items
            .Include(i => i.Category)   // load categories in the SAME query
            .ToListAsync();
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        // No Include here on purpose - Category will be lazy loaded later
        return await _context.Items.FirstOrDefaultAsync(i => i.ItemId == id);
    }

    public async Task<Item> AddAsync(Item item)
    {
        _context.Items.Add(item);
        await _context.SaveChangesAsync();

        // "new Item()" is not connected to lazy loading, so we load Category explicitly
        await _context.Entry(item).Reference(i => i.Category).LoadAsync();
        return item;
    }

    public async Task UpdateAsync(Item item)
    {
        _context.Items.Update(item);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Item item)
    {
        _context.Items.Remove(item);
        await _context.SaveChangesAsync();
    }

    // Is there ANOTHER item with this serial number? (excludeItemId = the item being edited, 0 = none)
    public async Task<bool> SerialNumberExistsAsync(string serialNumber, int excludeItemId)
    {
        return await _context.Items
            .AnyAsync(i => i.SerialNumber == serialNumber && i.ItemId != excludeItemId);
    }

    // Does this item appear in the Loans table at all?
    public async Task<bool> HasLoansAsync(int itemId)
    {
        return await _context.Loans.AnyAsync(l => l.ItemId == itemId);
    }
}
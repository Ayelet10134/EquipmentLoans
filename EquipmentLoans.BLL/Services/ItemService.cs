using EquipmentLoans.DAL.Models;
using EquipmentLoans.DAL.Repositories;
using EquipmentLoans.DTO;

namespace EquipmentLoans.BLL.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly ICategoryRepository _categoryRepository;          

    public ItemService(IItemRepository itemRepository,
                       ICategoryRepository categoryRepository)        
    {
        _itemRepository = itemRepository;
        _categoryRepository = categoryRepository;                     
    }

    public async Task<List<ItemDto>> GetAllAsync()
    {
        var items = await _itemRepository.GetAllAsync();
        return items.Select(ToDto).ToList();
    }

    public async Task<ItemDto?> GetByIdAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);
        if (item == null)
            return null;

        return ToDto(item);                              // item.Category is LAZY LOADED inside ToDto
    }

    public async Task<ItemDto> CreateAsync(ItemInputDto dto)
    {
        await ValidateAsync(dto, 0);

        var item = new Item();
        CopyToEntity(dto, item);
        await _itemRepository.AddAsync(item);
        return ToDto(item);
    }

    public async Task<bool> UpdateAsync(int id, ItemInputDto dto)
    {
        var item = await _itemRepository.GetByIdAsync(id);
        if (item == null)
            return false;

        await ValidateAsync(dto, id);
        CopyToEntity(dto, item);
        await _itemRepository.UpdateAsync(item);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id);
        if (item == null)
            return false;

        if (await _itemRepository.HasLoansAsync(id))
            throw new BusinessException("Cannot delete an item that has loan history");

        await _itemRepository.DeleteAsync(item);
        return true;
    }

    // ---------- business rules ----------
    private async Task ValidateAsync(ItemInputDto dto, int currentItemId)
    {
        if (dto.PurchaseDate > DateOnly.FromDateTime(DateTime.Today))
            throw new BusinessException("Purchase date cannot be in the future");

        if (!await _categoryRepository.ExistsAsync(dto.CategoryId))                 
            throw new BusinessException($"Category {dto.CategoryId} does not exist"); 

        if (await _itemRepository.SerialNumberExistsAsync(dto.SerialNumber.Trim(), currentItemId))
            throw new BusinessException($"Serial number '{dto.SerialNumber}' already exists");
    }

    // ---------- mapping ----------
    private static ItemDto ToDto(Item item)
    {
        return new ItemDto
        {
            ItemId = item.ItemId,
            Name = item.Name,
            SerialNumber = item.SerialNumber,
            CategoryId = item.CategoryId,
            CategoryName = item.Category.Name,
            PurchaseDate = item.PurchaseDate,
            Status = item.Status,
            Description = item.Description
        };
    }

    private static void CopyToEntity(ItemInputDto dto, Item item)
    {
        item.Name = dto.Name.Trim();
        item.SerialNumber = dto.SerialNumber.Trim();
        item.CategoryId = dto.CategoryId;
        item.PurchaseDate = dto.PurchaseDate;
        item.Status = dto.Status;
        item.Description = dto.Description;
    }
}
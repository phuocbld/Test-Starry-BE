using PriceManagement.Application.DTOs;

namespace PriceManagement.Application.Interfaces;

public interface IItemService
{
    Task<ItemDto> CreateAsync(ItemCreateRequest request);
    Task<ItemDto> UpdateAsync(int id, ItemUpdateRequest request);
    Task<ItemDto?> GetByIdAsync(int id);
    Task<List<ItemDto>> GetListAsync(ItemQueryParameters query);
    Task<ItemSupplierPriceDto> GetSupplierPricesAsync(int id);
}

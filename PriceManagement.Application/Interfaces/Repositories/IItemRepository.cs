using PriceManagement.Application.DTOs;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Interfaces.Repositories;

public interface IItemRepository
{
    Task<Item?> GetByIdAsync(int id);
    Task<Item?> GetByCodeAsync(string itemCode);
    Task<List<Item>> GetListAsync(ItemQueryParameters query);
    Task<Item> AddAsync(Item item);
    Task UpdateAsync(Item item);
}

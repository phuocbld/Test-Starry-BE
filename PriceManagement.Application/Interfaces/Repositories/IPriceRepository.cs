using PriceManagement.Application.DTOs;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Interfaces.Repositories;

public interface IPriceRepository
{
    Task<Price?> GetByIdAsync(int id);
    Task<List<Price>> GetListAsync(PriceQueryParameters query);
    Task<List<Price>> GetByItemIdAsync(int itemId);
    Task<List<Price>> GetLatestPricesAsync();
    Task<Price> AddAsync(Price price);
    Task UpdateAsync(Price price);
}

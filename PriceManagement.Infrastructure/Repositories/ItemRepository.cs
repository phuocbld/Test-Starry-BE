using Microsoft.EntityFrameworkCore;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;
using PriceManagement.Infrastructure.Data;

namespace PriceManagement.Infrastructure.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly AppDbContext _dbContext;

    public ItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Item> AddAsync(Item item)
    {
        _dbContext.Items.Add(item);
        await _dbContext.SaveChangesAsync();
        return item;
    }

    public Task<Item?> GetByCodeAsync(string itemCode)
    {
        return _dbContext.Items.FirstOrDefaultAsync(x => x.ItemCode == itemCode);
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        return _dbContext.Items.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Item>> GetListAsync(ItemQueryParameters query)
    {
        var data = _dbContext.Items.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var keyword = query.Keyword.Trim();
            data = data.Where(x => x.ItemCode.Contains(keyword) || x.ItemName.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            data = data.Where(x => x.Status == status);
        }

        var desc = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        data = (query.SortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "itemcode" => desc ? data.OrderByDescending(x => x.ItemCode) : data.OrderBy(x => x.ItemCode),
            "itemname" => desc ? data.OrderByDescending(x => x.ItemName) : data.OrderBy(x => x.ItemName),
            "createdat" => desc ? data.OrderByDescending(x => x.CreatedAt) : data.OrderBy(x => x.CreatedAt),
            _ => desc ? data.OrderByDescending(x => x.Id) : data.OrderBy(x => x.Id)
        };

        return await data.ToListAsync();
    }

    public async Task UpdateAsync(Item item)
    {
        _dbContext.Items.Update(item);
        await _dbContext.SaveChangesAsync();
    }
}

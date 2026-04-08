using Microsoft.EntityFrameworkCore;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;
using PriceManagement.Infrastructure.Data;

namespace PriceManagement.Infrastructure.Repositories;

public class PriceRepository : IPriceRepository
{
    private readonly AppDbContext _dbContext;

    public PriceRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Price> AddAsync(Price price)
    {
        _dbContext.Prices.Add(price);
        await _dbContext.SaveChangesAsync();
        return await GetByIdAsync(price.Id) ?? price;
    }

    public Task<Price?> GetByIdAsync(int id)
    {
        return _dbContext.Prices
            .Include(x => x.Item)
            .Include(x => x.Supplier)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Price>> GetByItemIdAsync(int itemId)
    {
        return await _dbContext.Prices
            .Include(x => x.Supplier)
            .Where(x => x.ItemId == itemId)
            .OrderByDescending(x => x.EffectiveDate)
            .ToListAsync();
    }

    public async Task<List<Price>> GetLatestPricesAsync()
    {
        var query = from p in _dbContext.Prices
                    join latest in (
                        from x in _dbContext.Prices
                        group x by new { x.ItemId, x.SupplierId } into g
                        select new
                        {
                            g.Key.ItemId,
                            g.Key.SupplierId,
                            MaxDate = g.Max(x => x.EffectiveDate)
                        }
                    ) on new { p.ItemId, p.SupplierId, p.EffectiveDate }
                    equals new { latest.ItemId, latest.SupplierId, EffectiveDate = latest.MaxDate }
                    select p;

        return await query
            .Include(x => x.Item)
            .Include(x => x.Supplier)
            .OrderByDescending(x => x.EffectiveDate)
            .ToListAsync();
    }

    public async Task<List<Price>> GetListAsync(PriceQueryParameters query)
    {
        var data = _dbContext.Prices
            .Include(x => x.Item)
            .Include(x => x.Supplier)
            .AsQueryable();

        if (query.ItemId.HasValue)
        {
            data = data.Where(x => x.ItemId == query.ItemId.Value);
        }

        if (query.SupplierId.HasValue)
        {
            data = data.Where(x => x.SupplierId == query.SupplierId.Value);
        }

        if (query.EffectiveFrom.HasValue)
        {
            data = data.Where(x => x.EffectiveDate >= query.EffectiveFrom.Value);
        }

        if (query.EffectiveTo.HasValue)
        {
            data = data.Where(x => x.EffectiveDate <= query.EffectiveTo.Value);
        }

        var desc = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        data = (query.SortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "price" => desc ? data.OrderByDescending(x => x.PriceValue) : data.OrderBy(x => x.PriceValue),
            "createdat" => desc ? data.OrderByDescending(x => x.CreatedAt) : data.OrderBy(x => x.CreatedAt),
            _ => desc ? data.OrderByDescending(x => x.EffectiveDate) : data.OrderBy(x => x.EffectiveDate)
        };

        return await data.ToListAsync();
    }

    public async Task UpdateAsync(Price price)
    {
        _dbContext.Prices.Update(price);
        await _dbContext.SaveChangesAsync();
    }
}

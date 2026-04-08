using Microsoft.EntityFrameworkCore;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;
using PriceManagement.Infrastructure.Data;

namespace PriceManagement.Infrastructure.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _dbContext;

    public SupplierRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Supplier> AddAsync(Supplier supplier)
    {
        _dbContext.Suppliers.Add(supplier);
        await _dbContext.SaveChangesAsync();
        return supplier;
    }

    public Task<Supplier?> GetByCodeAsync(string supplierCode)
    {
        return _dbContext.Suppliers.FirstOrDefaultAsync(x => x.SupplierCode == supplierCode);
    }

    public Task<Supplier?> GetByIdAsync(int id)
    {
        return _dbContext.Suppliers.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Supplier>> GetListAsync(SupplierQueryParameters query)
    {
        var data = _dbContext.Suppliers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var keyword = query.Keyword.Trim();
            data = data.Where(x => x.SupplierCode.Contains(keyword) || x.SupplierName.Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            data = data.Where(x => x.Status == status);
        }

        var desc = string.Equals(query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        data = (query.SortBy ?? string.Empty).ToLowerInvariant() switch
        {
            "suppliercode" => desc ? data.OrderByDescending(x => x.SupplierCode) : data.OrderBy(x => x.SupplierCode),
            "suppliername" => desc ? data.OrderByDescending(x => x.SupplierName) : data.OrderBy(x => x.SupplierName),
            "createdat" => desc ? data.OrderByDescending(x => x.CreatedAt) : data.OrderBy(x => x.CreatedAt),
            _ => desc ? data.OrderByDescending(x => x.Id) : data.OrderBy(x => x.Id)
        };

        return await data.ToListAsync();
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _dbContext.Suppliers.Update(supplier);
        await _dbContext.SaveChangesAsync();
    }
}

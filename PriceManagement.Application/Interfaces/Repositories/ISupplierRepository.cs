using PriceManagement.Application.DTOs;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Interfaces.Repositories;

public interface ISupplierRepository
{
    Task<Supplier?> GetByIdAsync(int id);
    Task<Supplier?> GetByCodeAsync(string supplierCode);
    Task<List<Supplier>> GetListAsync(SupplierQueryParameters query);
    Task<Supplier> AddAsync(Supplier supplier);
    Task UpdateAsync(Supplier supplier);
}

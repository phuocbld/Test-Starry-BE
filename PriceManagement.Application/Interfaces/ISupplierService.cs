using PriceManagement.Application.DTOs;

namespace PriceManagement.Application.Interfaces;

public interface ISupplierService
{
    Task<SupplierDto> CreateAsync(SupplierCreateRequest request);
    Task<SupplierDto> UpdateAsync(int id, SupplierUpdateRequest request);
    Task<SupplierDto?> GetByIdAsync(int id);
    Task<List<SupplierDto>> GetListAsync(SupplierQueryParameters query);
}

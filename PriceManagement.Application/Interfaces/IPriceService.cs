using PriceManagement.Application.DTOs;

namespace PriceManagement.Application.Interfaces;

public interface IPriceService
{
    Task<PriceDto> CreateAsync(PriceCreateRequest request);
    Task<PriceDto> UpdateAsync(int id, PriceUpdateRequest request);
    Task<PriceDto?> GetByIdAsync(int id);
    Task<List<PriceDto>> GetListAsync(PriceQueryParameters query);
    Task<List<PriceDto>> GetLatestPricesAsync();
}

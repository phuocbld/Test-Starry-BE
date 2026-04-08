using PriceManagement.Application.Common.Exceptions;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Services;

public class PriceService : IPriceService
{
    private readonly IPriceRepository _priceRepository;
    private readonly IItemRepository _itemRepository;
    private readonly ISupplierRepository _supplierRepository;

    public PriceService(
        IPriceRepository priceRepository,
        IItemRepository itemRepository,
        ISupplierRepository supplierRepository)
    {
        _priceRepository = priceRepository;
        _itemRepository = itemRepository;
        _supplierRepository = supplierRepository;
    }

    public async Task<PriceDto> CreateAsync(PriceCreateRequest request)
    {
        await ValidateRequestAsync(
            request.ItemId,
            request.SupplierId,
            request.Price,
            request.Currency,
            request.EffectiveDate);

        var entity = new Price
        {
            ItemId = request.ItemId,
            SupplierId = request.SupplierId,
            PriceValue = request.Price,
            Currency = request.Currency.Trim(),
            EffectiveDate = request.EffectiveDate,
            Remark = request.Remark?.Trim()
        };

        var created = await _priceRepository.AddAsync(entity);
        return MapPrice(created);
    }

    public async Task<PriceDto?> GetByIdAsync(int id)
    {
        var price = await _priceRepository.GetByIdAsync(id);
        return price is null ? null : MapPrice(price);
    }

    public async Task<List<PriceDto>> GetLatestPricesAsync()
    {
        var prices = await _priceRepository.GetLatestPricesAsync();
        return prices.Select(MapPrice).ToList();
    }

    public async Task<List<PriceDto>> GetListAsync(PriceQueryParameters query)
    {
        var prices = await _priceRepository.GetListAsync(query);
        return prices.Select(MapPrice).ToList();
    }

    public async Task<PriceDto> UpdateAsync(int id, PriceUpdateRequest request)
    {
        await ValidateRequestAsync(
            request.ItemId,
            request.SupplierId,
            request.Price,
            request.Currency,
            request.EffectiveDate);

        var entity = await _priceRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Price not found.");

        entity.ItemId = request.ItemId;
        entity.SupplierId = request.SupplierId;
        entity.PriceValue = request.Price;
        entity.Currency = request.Currency.Trim();
        entity.EffectiveDate = request.EffectiveDate;
        entity.Remark = request.Remark?.Trim();

        await _priceRepository.UpdateAsync(entity);
        return MapPrice(entity);
    }

    // Validate cross-entity consistency and value constraints before persistence.
    private async Task ValidateRequestAsync(int itemId, int supplierId, decimal price, string currency, DateTime effectiveDate)
    {
        if (price < 0)
        {
            throw new ValidationException("Price must be non-negative.");
        }

        if (effectiveDate == default)
        {
            throw new ValidationException("EffectiveDate is required.");
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length > 10)
        {
            throw new ValidationException("Currency is required and must be at most 10 characters.");
        }

        var item = await _itemRepository.GetByIdAsync(itemId);
        if (item is null)
        {
            throw new ValidationException("ItemId does not exist.");
        }

        var supplier = await _supplierRepository.GetByIdAsync(supplierId);
        if (supplier is null)
        {
            throw new ValidationException("SupplierId does not exist.");
        }
    }

    private static PriceDto MapPrice(Price price)
    {
        return new PriceDto
        {
            Id = price.Id,
            ItemId = price.ItemId,
            ItemCode = price.Item?.ItemCode ?? string.Empty,
            ItemName = price.Item?.ItemName ?? string.Empty,
            SupplierId = price.SupplierId,
            SupplierCode = price.Supplier?.SupplierCode ?? string.Empty,
            SupplierName = price.Supplier?.SupplierName ?? string.Empty,
            Price = price.PriceValue,
            Currency = price.Currency,
            EffectiveDate = price.EffectiveDate,
            Remark = price.Remark,
            CreatedAt = price.CreatedAt,
            UpdatedAt = price.UpdatedAt
        };
    }
}

using PriceManagement.Application.Common.Exceptions;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly IPriceRepository _priceRepository;

    public ItemService(IItemRepository itemRepository, IPriceRepository priceRepository)
    {
        _itemRepository = itemRepository;
        _priceRepository = priceRepository;
    }

    public async Task<ItemDto> CreateAsync(ItemCreateRequest request)
    {
        ValidateRequest(request.ItemCode, request.ItemName, request.Status, request.Description, request.Unit);

        var duplicated = await _itemRepository.GetByCodeAsync(request.ItemCode.Trim());
        if (duplicated is not null)
        {
            throw new ConflictException("Item code already exists.");
        }

        var entity = new Item
        {
            ItemCode = request.ItemCode.Trim(),
            ItemName = request.ItemName.Trim(),
            Description = request.Description?.Trim(),
            Unit = request.Unit?.Trim(),
            Status = request.Status.Trim()
        };

        var created = await _itemRepository.AddAsync(entity);
        return MapItem(created);
    }

    public async Task<ItemDto?> GetByIdAsync(int id)
    {
        var entity = await _itemRepository.GetByIdAsync(id);
        return entity is null ? null : MapItem(entity);
    }

    public async Task<List<ItemDto>> GetListAsync(ItemQueryParameters query)
    {
        var items = await _itemRepository.GetListAsync(query);
        return items.Select(MapItem).ToList();
    }

    public async Task<ItemSupplierPriceDto> GetSupplierPricesAsync(int id)
    {
        var item = await _itemRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Item not found.");

        var prices = await _priceRepository.GetByItemIdAsync(id);
        return new ItemSupplierPriceDto
        {
            Item = MapItem(item),
            SupplierPrices = prices
                .OrderByDescending(x => x.EffectiveDate)
                .Select(x => new SupplierPriceRowDto
                {
                    PriceId = x.Id,
                    SupplierId = x.SupplierId,
                    SupplierCode = x.Supplier.SupplierCode,
                    SupplierName = x.Supplier.SupplierName,
                    Price = x.PriceValue,
                    Currency = x.Currency,
                    EffectiveDate = x.EffectiveDate,
                    Remark = x.Remark
                })
                .ToList()
        };
    }

    public async Task<ItemDto> UpdateAsync(int id, ItemUpdateRequest request)
    {
        ValidateRequest(request.ItemCode, request.ItemName, request.Status, request.Description, request.Unit);

        var entity = await _itemRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Item not found.");

        var duplicated = await _itemRepository.GetByCodeAsync(request.ItemCode.Trim());
        if (duplicated is not null && duplicated.Id != id)
        {
            throw new ConflictException("Item code already exists.");
        }

        entity.ItemCode = request.ItemCode.Trim();
        entity.ItemName = request.ItemName.Trim();
        entity.Description = request.Description?.Trim();
        entity.Unit = request.Unit?.Trim();
        entity.Status = request.Status.Trim();

        await _itemRepository.UpdateAsync(entity);
        return MapItem(entity);
    }

    // Validate item payload against basic business and schema rules.
    private static void ValidateRequest(
        string itemCode,
        string itemName,
        string status,
        string? description,
        string? unit)
    {
        if (string.IsNullOrWhiteSpace(itemCode) || itemCode.Trim().Length > 50)
        {
            throw new ValidationException("ItemCode is required and must be at most 50 characters.");
        }

        if (string.IsNullOrWhiteSpace(itemName) || itemName.Trim().Length > 255)
        {
            throw new ValidationException("ItemName is required and must be at most 255 characters.");
        }

        if (description?.Length > 4000)
        {
            throw new ValidationException("Description exceeds maximum allowed length.");
        }

        if (unit?.Length > 50)
        {
            throw new ValidationException("Unit must be at most 50 characters.");
        }

        if (string.IsNullOrWhiteSpace(status) || status.Trim().Length > 20)
        {
            throw new ValidationException("Status is required and must be at most 20 characters.");
        }
    }

    private static ItemDto MapItem(Item item)
    {
        return new ItemDto
        {
            Id = item.Id,
            ItemCode = item.ItemCode,
            ItemName = item.ItemName,
            Description = item.Description,
            Unit = item.Unit,
            Status = item.Status,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt
        };
    }
}

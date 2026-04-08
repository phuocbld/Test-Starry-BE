using System.Text.RegularExpressions;
using PriceManagement.Application.Common.Exceptions;
using PriceManagement.Application.DTOs;
using PriceManagement.Application.Interfaces;
using PriceManagement.Application.Interfaces.Repositories;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<SupplierDto> CreateAsync(SupplierCreateRequest request)
    {
        ValidateRequest(request);

        var duplicated = await _supplierRepository.GetByCodeAsync(request.SupplierCode.Trim());
        if (duplicated is not null)
        {
            throw new ConflictException("Supplier code already exists.");
        }

        var entity = new Supplier
        {
            SupplierCode = request.SupplierCode.Trim(),
            SupplierName = request.SupplierName.Trim(),
            ContactPerson = request.ContactPerson?.Trim(),
            Email = request.Email?.Trim(),
            Phone = request.Phone?.Trim(),
            Address = request.Address?.Trim(),
            Status = request.Status.Trim()
        };

        var created = await _supplierRepository.AddAsync(entity);
        return MapSupplier(created);
    }

    public async Task<SupplierDto?> GetByIdAsync(int id)
    {
        var entity = await _supplierRepository.GetByIdAsync(id);
        return entity is null ? null : MapSupplier(entity);
    }

    public async Task<List<SupplierDto>> GetListAsync(SupplierQueryParameters query)
    {
        var suppliers = await _supplierRepository.GetListAsync(query);
        return suppliers.Select(MapSupplier).ToList();
    }

    public async Task<SupplierDto> UpdateAsync(int id, SupplierUpdateRequest request)
    {
        ValidateRequest(request);

        var entity = await _supplierRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Supplier not found.");

        var duplicated = await _supplierRepository.GetByCodeAsync(request.SupplierCode.Trim());
        if (duplicated is not null && duplicated.Id != id)
        {
            throw new ConflictException("Supplier code already exists.");
        }

        entity.SupplierCode = request.SupplierCode.Trim();
        entity.SupplierName = request.SupplierName.Trim();
        entity.ContactPerson = request.ContactPerson?.Trim();
        entity.Email = request.Email?.Trim();
        entity.Phone = request.Phone?.Trim();
        entity.Address = request.Address?.Trim();
        entity.Status = request.Status.Trim();

        await _supplierRepository.UpdateAsync(entity);
        return MapSupplier(entity);
    }

    // Keep email validation lightweight and deterministic for API input checks.
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private static void ValidateRequest(SupplierCreateRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SupplierCode) || request.SupplierCode.Trim().Length > 50)
        {
            throw new ValidationException("SupplierCode is required and must be at most 50 characters.");
        }

        if (string.IsNullOrWhiteSpace(request.SupplierName) || request.SupplierName.Trim().Length > 255)
        {
            throw new ValidationException("SupplierName is required and must be at most 255 characters.");
        }

        if (!string.IsNullOrWhiteSpace(request.Email) && !EmailRegex.IsMatch(request.Email.Trim()))
        {
            throw new ValidationException("Email format is invalid.");
        }

        if (request.ContactPerson?.Length > 255 || request.Email?.Length > 255 || request.Phone?.Length > 50)
        {
            throw new ValidationException("Supplier contact fields exceed allowed length.");
        }

        if (string.IsNullOrWhiteSpace(request.Status) || request.Status.Trim().Length > 20)
        {
            throw new ValidationException("Status is required and must be at most 20 characters.");
        }
    }

    private static void ValidateRequest(SupplierUpdateRequest request)
    {
        ValidateRequest(new SupplierCreateRequest
        {
            SupplierCode = request.SupplierCode,
            SupplierName = request.SupplierName,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address,
            Status = request.Status
        });
    }

    private static SupplierDto MapSupplier(Supplier supplier)
    {
        return new SupplierDto
        {
            Id = supplier.Id,
            SupplierCode = supplier.SupplierCode,
            SupplierName = supplier.SupplierName,
            ContactPerson = supplier.ContactPerson,
            Email = supplier.Email,
            Phone = supplier.Phone,
            Address = supplier.Address,
            Status = supplier.Status,
            CreatedAt = supplier.CreatedAt,
            UpdatedAt = supplier.UpdatedAt
        };
    }
}

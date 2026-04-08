namespace PriceManagement.Application.DTOs;

public class PriceCreateRequest
{
    public int ItemId { get; set; }
    public int SupplierId { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "VND";
    public DateTime EffectiveDate { get; set; }
    public string? Remark { get; set; }
}

public class PriceUpdateRequest
{
    public int ItemId { get; set; }
    public int SupplierId { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "VND";
    public DateTime EffectiveDate { get; set; }
    public string? Remark { get; set; }
}

public class PriceDto
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public string? Remark { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ItemSupplierPriceDto
{
    public ItemDto Item { get; set; } = new();
    public List<SupplierPriceRowDto> SupplierPrices { get; set; } = new();
}

public class SupplierPriceRowDto
{
    public int PriceId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public string? Remark { get; set; }
}

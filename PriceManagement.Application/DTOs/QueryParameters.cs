namespace PriceManagement.Application.DTOs;

public class ItemQueryParameters
{
    public string? Keyword { get; set; }
    public string? Status { get; set; }
    public string? SortBy { get; set; } = "id";
    public string? SortDirection { get; set; } = "asc";
}

public class SupplierQueryParameters
{
    public string? Keyword { get; set; }
    public string? Status { get; set; }
    public string? SortBy { get; set; } = "id";
    public string? SortDirection { get; set; } = "asc";
}

public class PriceQueryParameters
{
    public int? ItemId { get; set; }
    public int? SupplierId { get; set; }
    public DateTime? EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public string? SortBy { get; set; } = "effectiveDate";
    public string? SortDirection { get; set; } = "desc";
}

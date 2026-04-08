namespace PriceManagement.Domain.Entities
{
    public class Price
    {
        public int Id { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; } = null!;

        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;

        public decimal PriceValue { get; set; }
        public string Currency { get; set; } = "VND";
        public DateTime EffectiveDate { get; set; }
        public string? Remark { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}

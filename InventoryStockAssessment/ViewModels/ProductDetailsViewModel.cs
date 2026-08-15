namespace InventoryStockAssessment.ViewModels
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }

        public string Sku { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int ReorderLevel { get; set; }

        public int CurrentStock { get; set; }

        public bool IsLowStock =>
            CurrentStock <= ReorderLevel;

        public List<StockMovementViewModel> Movements { get; set; }
            = new();
    }

    public class StockMovementViewModel
    {
        public int Id { get; set; }

        public string Type { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string? Note { get; set; }

        public DateTime CreatedUtc { get; set; }
    }
}
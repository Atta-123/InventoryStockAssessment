namespace InventoryStockAssessment.ViewModels
{
    public class ProductListViewModel
    {
        public int Id { get; set; }

        public string Sku { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public int ReorderLevel { get; set; }

        public int CurrentStock { get; set; }

        public bool IsLowStock =>
            CurrentStock <= ReorderLevel;
    }
}
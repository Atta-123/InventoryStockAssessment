using InventoryStockAssessment.Models.InventoryStockAssessment.Models;
using System.ComponentModel.DataAnnotations;

namespace InventoryStockAssessment.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public StockMovementType Type { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [StringLength(500)]
        public string? Note { get; set; }

        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Product Product { get; set; } = null!;
    }
}
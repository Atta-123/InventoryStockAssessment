using InventoryStockAssessment.Models;
using InventoryStockAssessment.Models.InventoryStockAssessment.Models;
using System.ComponentModel.DataAnnotations;

namespace InventoryStockAssessment.ViewModels
{
    public class CreateStockMovementViewModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int CurrentStock { get; set; }

        [Required(ErrorMessage = "Movement type is required.")]
        public StockMovementType Type { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
        public int Quantity { get; set; }

        [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters.")]
        public string? Note { get; set; }
    }
}
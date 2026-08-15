using System.ComponentModel.DataAnnotations;

namespace InventoryStockAssessment.ViewModels
{
    public class EditProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "SKU is required.")]
        [StringLength(50)]
        public string Sku { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product name is required.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "Reorder level cannot be negative.")]
        public int ReorderLevel { get; set; }
    }
}
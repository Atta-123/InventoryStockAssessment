using InventoryStockAssessment.Models;
using InventoryStockAssessment.ViewModels;

namespace InventoryStockAssessment.Services
{
    public interface IProductService
    {
        Task<List<ProductListViewModel>> GetAllAsync(string? search = null);

        Task<Product?> GetByIdAsync(int id);

        Task<bool> SkuExistsAsync(string sku, int? excludeProductId = null);

        Task<Product> CreateAsync(Product product);

        Task<bool> UpdateAsync(Product product);

        Task<ProductDetailsViewModel?> GetDetailsAsync(int id);
        Task<bool> DeactivateAsync(int id);

    }
}
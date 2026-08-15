using InventoryStockAssessment.Models.InventoryStockAssessment.Models;

namespace InventoryStockAssessment.Services
{
    public interface IStockService
    {
        Task<int> GetCurrentStockAsync(int productId);

        Task<(bool Success, string? ErrorMessage)> AddMovementAsync(
             int productId,
             StockMovementType type,
             int quantity,
             string? note);
    }
}
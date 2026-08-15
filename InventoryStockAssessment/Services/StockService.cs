using InventoryStockAssessment.Data;
using InventoryStockAssessment.Models;
using InventoryStockAssessment.Models.InventoryStockAssessment.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryStockAssessment.Services
{
    public class StockService : IStockService
    {
        private readonly ApplicationDbContext _context;

        public StockService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetCurrentStockAsync(int productId)
        {
            var movements = await _context.StockMovements
                .Where(x => x.ProductId == productId)
                .Select(x => new
                {
                    x.Type,
                    x.Quantity
                })
                .ToListAsync();

            var stock = movements.Sum(x =>
                x.Type == StockMovementType.In
                    ? x.Quantity
                    : -x.Quantity);

            return stock;
        }

        public async Task<(bool Success, string? ErrorMessage)> AddMovementAsync(
           int productId,
           StockMovementType type,
           int quantity,
           string? note)
        {
            // Quantity validation
            if (quantity <= 0)
            {
                return (
                    false,
                    "Quantity must be greater than zero."
                );
            }

            // Check product
            var productExists = await _context.Products
                .AnyAsync(p =>
                    p.Id == productId &&
                    p.IsActive);

            if (!productExists)
            {
                return (
                    false,
                    "Product was not found."
                );
            }

            // Get current stock
            var currentStock =
                await GetCurrentStockAsync(productId);

            // Prevent insufficient stock
            if (type == StockMovementType.Out &&
                quantity > currentStock)
            {
                return (
                    false,
                    $"Insufficient stock. Current stock is {currentStock}."
                );
            }

            // Create movement
            var movement = new StockMovement
            {
                ProductId = productId,
                Type = type,
                Quantity = quantity,
                Note = note?.Trim(),
                CreatedUtc = DateTime.UtcNow
            };

            _context.StockMovements.Add(movement);

            await _context.SaveChangesAsync();

            return (
                true,
                null
            );
        }
    

    
}
}


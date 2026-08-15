using InventoryStockAssessment.Data;
using InventoryStockAssessment.Models;
using InventoryStockAssessment.Models.InventoryStockAssessment.Models;
using InventoryStockAssessment.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace InventoryStockAssessment.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductListViewModel>> GetAllAsync(string? search = null) { 
            var query = _context.Products.Where(p => p.IsActive).AsQueryable(); if (!string.IsNullOrWhiteSpace(search)) 
            { search = search.Trim(); query = query.Where(p => p.Sku.Contains(search) || p.Name.Contains(search)); } 
            var products = await query.OrderBy(p => p.Name).Select(p => new ProductListViewModel
            { Id = p.Id, Sku = p.Sku, Name = p.Name, ReorderLevel = p.ReorderLevel, 
                CurrentStock = p.StockMovements.Sum(sm => sm.Type == StockMovementType.In ? sm.Quantity : -sm.Quantity) }
            ).ToListAsync(); return products; }
        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.StockMovements)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<ProductDetailsViewModel?> GetDetailsAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.StockMovements)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return null;
            }

            var currentStock = product.StockMovements.Sum(sm =>
                sm.Type == StockMovementType.In
                    ? sm.Quantity
                    : -sm.Quantity);

            var model = new ProductDetailsViewModel
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                Description = product.Description,
                ReorderLevel = product.ReorderLevel,
                CurrentStock = currentStock,

                Movements = product.StockMovements
                    .OrderByDescending(sm => sm.CreatedUtc)
                    .Select(sm => new StockMovementViewModel
                    {
                        Id = sm.Id,
                        Type = sm.Type.ToString(),
                        Quantity = sm.Quantity,
                        Note = sm.Note,
                        CreatedUtc = sm.CreatedUtc
                    })
                    .ToList()
            };

            return model;
        }

        public async Task<bool> SkuExistsAsync(
            string sku,
            int? excludeProductId = null)
        {
            var normalizedSku = sku.Trim();

            var query = _context.Products
                .Where(p => p.Sku == normalizedSku);

            if (excludeProductId.HasValue)
            {
                query = query.Where(p =>
                    p.Id != excludeProductId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Product> CreateAsync(Product product)
        {
            product.Sku = product.Sku.Trim();
            product.Name = product.Name.Trim();

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> UpdateAsync(Product product)
        {
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            if (existingProduct == null)
            {
                return false;
            }

            existingProduct.Sku = product.Sku.Trim();
            existingProduct.Name = product.Name.Trim();
            existingProduct.Description = product.Description?.Trim();
            existingProduct.ReorderLevel = product.ReorderLevel;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return false;
            }

            product.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
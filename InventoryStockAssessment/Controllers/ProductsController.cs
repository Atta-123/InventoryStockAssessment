using InventoryStockAssessment.Models;
using InventoryStockAssessment.Models.InventoryStockAssessment.Models;
using InventoryStockAssessment.Services;
using InventoryStockAssessment.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace InventoryStockAssessment.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly IStockService _stockService;

        public ProductsController(IProductService productService, IStockService stockService)
        {
            _productService = productService;
            _stockService = stockService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var products = await _productService.GetAllAsync(search);

            ViewBag.Search = search;

            return View(products);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _productService.SkuExistsAsync(model.Sku))
            {
                ModelState.AddModelError(
                    nameof(model.Sku),
                    $"SKU '{model.Sku}' already exists.");

                return View(model);
            }

            var product = new Product
            {
                Sku = model.Sku.Trim(),
                Name = model.Name.Trim(),
                Description = model.Description?.Trim(),
                ReorderLevel = model.ReorderLevel,
                IsActive = true,
                CreatedUtc = DateTime.UtcNow
            };

            await _productService.CreateAsync(product);

            TempData["SuccessMessage"] = "Product created successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AddMovement(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            var currentStock = await _stockService
                .GetCurrentStockAsync(id);

            var model = new CreateStockMovementViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                CurrentStock = currentStock,
                Type = StockMovementType.In,
                Quantity = 1
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMovement(
    CreateStockMovementViewModel model)
        {
            var product = await _productService
                .GetByIdAsync(model.ProductId);

            if (product == null)
            {
                return NotFound();
            }

            model.ProductName = product.Name;

            model.CurrentStock = await _stockService
                .GetCurrentStockAsync(model.ProductId);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _stockService.AddMovementAsync(
                model.ProductId,
                model.Type,
                model.Quantity,
                model.Note);

            if (!result.Success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    result.ErrorMessage!);

                model.CurrentStock = await _stockService
                    .GetCurrentStockAsync(model.ProductId);

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Stock movement added successfully.";

            return RedirectToAction(
                nameof(Details),
                new { id = model.ProductId });
        }


        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetDetailsAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            var model = new EditProductViewModel
            {
                Id = product.Id,
                Sku = product.Sku,
                Name = product.Name,
                Description = product.Description,
                ReorderLevel = product.ReorderLevel
            };

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var product = await _productService.GetByIdAsync(model.Id);

            if (product == null)
            {
                return NotFound();
            }

            // Check duplicate SKU
            var skuExists = await _productService.SkuExistsAsync(
                model.Sku,
                model.Id);

            if (skuExists)
            {
                ModelState.AddModelError(
                    nameof(model.Sku),
                    "This SKU already exists.");

                return View(model);
            }

            product.Sku = model.Sku.Trim();
            product.Name = model.Name.Trim();
            product.Description = model.Description?.Trim();
            product.ReorderLevel = model.ReorderLevel;

            var updated = await _productService.UpdateAsync(product);

            if (!updated)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to update product.");

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Product updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _productService.DeactivateAsync(id);

            if (!result)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] =
                "Product deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}

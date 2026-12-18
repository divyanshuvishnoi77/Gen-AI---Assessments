using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Catalog.Products;
using SmeErp.Web.Models.Catalog;

namespace SmeErp.Web.Controllers;

public class ProductsController : Controller
{
    private const int DefaultPageSize = 15;
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetListAsync(search, page, DefaultPageSize, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new ProductIndexViewModel
            {
                Search = search,
                Page = page,
                ErrorMessage = string.Join(" ", result.Errors),
            });
        }

        return View(new ProductIndexViewModel
        {
            List = result.Value,
            Search = search,
            Page = page,
        });
    }

    public IActionResult Create()
    {
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _productService.CreateAsync(MapToUpsert(model), cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["Success"] = "Product created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            TempData["Error"] = string.Join(" ", result.Errors);
            return RedirectToAction(nameof(Index));
        }

        var p = result.Value;
        return View(new ProductFormViewModel
        {
            Id = p.Id,
            Sku = p.Sku,
            Barcode = p.Barcode,
            Name = p.Name,
            Description = p.Description,
            UnitPrice = p.UnitPrice,
            QuantityOnHand = p.QuantityOnHand,
            GstPercent = p.GstPercent,
            IsActive = p.IsActive,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View(model);
        }

        var result = await _productService.UpdateAsync(id, MapToUpsert(model), cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model.Id = id;
            return View(model);
        }

        TempData["Success"] = "Product updated.";
        return RedirectToAction(nameof(Index));
    }

    private static ProductUpsertDto MapToUpsert(ProductFormViewModel model) =>
        new()
        {
            Sku = model.Sku,
            Barcode = model.Barcode,
            Name = model.Name,
            Description = model.Description,
            UnitPrice = model.UnitPrice,
            QuantityOnHand = model.QuantityOnHand,
            GstPercent = model.GstPercent,
            IsActive = model.IsActive,
        };
}
using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Catalog.Customers;
using SmeErp.Application.Catalog.Products;
using SmeErp.Application.Quotations;
using SmeErp.Web.Models.Quotations;

namespace SmeErp.Web.Controllers;

public class QuotationsController : Controller
{
    private const int DefaultPageSize = 15;
    private readonly IQuotationService _quotationService;
    private readonly ICustomerService _customerService;
    private readonly IProductService _productService;
    private readonly IQuotationPdfService _quotationPdfService;

    public QuotationsController(
        IQuotationService quotationService,
        ICustomerService customerService,
        IProductService productService,
        IQuotationPdfService quotationPdfService)
    {
        _quotationService = quotationService;
        _customerService = customerService;
        _productService = productService;
        _quotationPdfService = quotationPdfService;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _quotationService.GetListAsync(page, DefaultPageSize, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new QuotationIndexViewModel
            {
                Page = page,
                ErrorMessage = string.Join(" ", result.Errors),
            });
        }

        return View(new QuotationIndexViewModel { List = result.Value, Page = page });
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        var model = await BuildCreateViewModelAsync(new QuotationCreateViewModel(), cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(QuotationCreateViewModel model, CancellationToken cancellationToken = default)
    {
        model.Lines ??= new List<QuotationLineFormViewModel>();
        model.Lines = model.Lines.Where(l => l.ProductId > 0).ToList();

        if (model.Lines.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Add at least one line with a product.");
        }

        if (!ModelState.IsValid)
        {
            return View(await BuildCreateViewModelAsync(model, cancellationToken));
        }

        var dto = new QuotationCreateDto
        {
            CustomerId = model.CustomerId,
            QuotationDate = model.QuotationDate,
            ValidUntil = model.ValidUntil,
            Notes = model.Notes,
            Lines = model.Lines.Select(l => new QuotationLineInputDto
            {
                ProductId = l.ProductId,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                DiscountPercent = l.DiscountPercent,
                GstPercent = l.GstPercent,
            }).ToList(),
        };

        var result = await _quotationService.CreateAsync(dto, cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(await BuildCreateViewModelAsync(model, cancellationToken));
        }

        TempData["Success"] = "Quotation created.";
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpGet]
    public async Task<IActionResult> DownloadPdf(int id, CancellationToken cancellationToken = default)
    {
        var result = await _quotationPdfService.GenerateAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return NotFound();
        }

        var file = result.Value;
        return File(file.Content, "application/pdf", file.FileName);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken = default)
    {
        var result = await _quotationService.GetDetailAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            TempData["Error"] = string.Join(" ", result.Errors);
            return RedirectToAction(nameof(Index));
        }

        return View(result.Value);
    }

    private async Task<QuotationCreateViewModel> BuildCreateViewModelAsync(
        QuotationCreateViewModel model,
        CancellationToken cancellationToken)
    {
        var customers = await _customerService.GetListAsync(1, 500, cancellationToken);
        if (customers.Succeeded && customers.Value is not null)
        {
            model.Customers = customers.Value.Items
                .Select(c => new CustomerOption(c.Id, c.Name))
                .ToList();
        }

        var products = await _productService.GetListAsync(null, 1, 500, cancellationToken);
        if (products.Succeeded && products.Value is not null)
        {
            model.Products = products.Value.Items
                .Select(p => new ProductOption(p.Id, $"{p.Sku} — {p.Name}", p.UnitPrice, p.GstPercent))
                .ToList();
        }

        if (model.Lines.Count == 0)
        {
            model.Lines.Add(new QuotationLineFormViewModel());
        }

        return model;
    }
}
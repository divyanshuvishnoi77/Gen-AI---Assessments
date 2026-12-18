using Microsoft.AspNetCore.Mvc;
using SmeErp.Application.Catalog.Customers;
using SmeErp.Web.Models.Catalog;

namespace SmeErp.Web.Controllers;

public class CustomersController : Controller
{
    private const int DefaultPageSize = 15;
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _customerService.GetListAsync(page, DefaultPageSize, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            return View(new CustomerIndexViewModel
            {
                Page = page,
                ErrorMessage = string.Join(" ", result.Errors),
            });
        }

        return View(new CustomerIndexViewModel
        {
            List = result.Value,
            Page = page,
        });
    }

    public IActionResult Create()
    {
        return View(new CustomerFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _customerService.CreateAsync(MapToUpsert(model), cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["Success"] = "Customer created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var result = await _customerService.GetByIdAsync(id, cancellationToken);
        if (!result.Succeeded || result.Value is null)
        {
            TempData["Error"] = string.Join(" ", result.Errors);
            return RedirectToAction(nameof(Index));
        }

        var c = result.Value;
        return View(new CustomerFormViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email,
            Phone = c.Phone,
            BillingAddress = c.BillingAddress,
            Gstin = c.Gstin,
            IsActive = c.IsActive,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CustomerFormViewModel model, CancellationToken cancellationToken = default)
    {
        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View(model);
        }

        var result = await _customerService.UpdateAsync(id, MapToUpsert(model), cancellationToken);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            model.Id = id;
            return View(model);
        }

        TempData["Success"] = "Customer updated.";
        return RedirectToAction(nameof(Index));
    }

    private static CustomerUpsertDto MapToUpsert(CustomerFormViewModel model) =>
        new()
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            BillingAddress = model.BillingAddress,
            Gstin = model.Gstin,
            IsActive = model.IsActive,
        };
}
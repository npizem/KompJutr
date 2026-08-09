using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KompJutr.Configuration;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.Models.Enums;
using KompJutr.ViewModels.Administration;

namespace KompJutr.Controllers;

[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
[Route("administracija")]
public sealed class AdminController(ApplicationDbContext dbContext) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new AdminDashboardViewModel
        {
            Products = await dbContext.Products.CountAsync(cancellationToken),
            Orders = await dbContext.Orders.CountAsync(cancellationToken),
            Users = await dbContext.Users.CountAsync(cancellationToken),
            Revenue = await dbContext.Orders
                .Where(order => order.Status == OrderStatus.Completed)
                .SumAsync(order => (decimal?)order.Total, cancellationToken) ?? 0,
            RecentOrders = await dbContext.Orders
                .AsNoTracking()
                .OrderByDescending(order => order.CreatedAtUtc)
                .Take(5)
                .Select(order => new RecentOrderViewModel
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    CustomerName = order.User.DisplayName,
                    Status = order.Status,
                    Total = order.Total,
                    CreatedAtUtc = order.CreatedAtUtc
                })
                .ToListAsync(cancellationToken)
        };
        return View(model);
    }

    [HttpGet("izdelki")]
    public async Task<IActionResult> Products(CancellationToken cancellationToken)
    {
        var products = await dbContext.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .OrderBy(product => product.Name)
            .ToListAsync(cancellationToken);
        return View(products);
    }

    [HttpPost("izdelki/{id:long}/aktivnost")]
    public async Task<IActionResult> ToggleProduct(
        long id,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        product.IsActive = !product.IsActive;
        await dbContext.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Products));
    }

    [HttpGet("kategorije")]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var categories = await dbContext.Categories
            .AsNoTracking()
            .Include(category => category.Products)
            .OrderBy(category => category.DisplayOrder)
            .ToListAsync(cancellationToken);
        return View(categories);
    }

    [HttpGet("kategorije/nova")]
    public IActionResult CreateCategory() => View("CategoryForm", new CategoryFormViewModel());

    [HttpGet("kategorije/{id:int}/uredi")]
    public async Task<IActionResult> EditCategory(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        return View("CategoryForm", new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            IconName = category.IconName,
            DisplayOrder = category.DisplayOrder
        });
    }

    [HttpPost("kategorije/shrani")]
    public async Task<IActionResult> SaveCategory(
        CategoryFormViewModel model,
        CancellationToken cancellationToken)
    {
        var categoryName = model.Name.Trim();
        var duplicate = await dbContext.Categories.AnyAsync(
            category => category.Name == categoryName && category.Id != model.Id,
            cancellationToken);
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Name), "Kategorija s tem imenom že obstaja.");
        }

        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        Category category;
        if (model.Id.HasValue)
        {
            var existing = await dbContext.Categories.FindAsync(
                [model.Id.Value],
                cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }
            category = existing;
        }
        else
        {
            category = new Category();
            dbContext.Categories.Add(category);
        }

        category.Name = categoryName;
        category.IconName = string.IsNullOrWhiteSpace(model.IconName)
            ? null
            : model.IconName.Trim();
        category.DisplayOrder = model.DisplayOrder;
        await dbContext.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost("kategorije/{id:int}/izbrisi")]
    public async Task<IActionResult> DeleteCategory(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await dbContext.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        if (await dbContext.Products.AnyAsync(
                product => product.CategoryId == id,
                cancellationToken))
        {
            TempData["ErrorMessage"] = "Kategorije z izdelki ni mogoče izbrisati.";
            return RedirectToAction(nameof(Categories));
        }

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync(cancellationToken);
        TempData["StatusMessage"] = "Kategorija je bila izbrisana.";
        return RedirectToAction(nameof(Categories));
    }
}

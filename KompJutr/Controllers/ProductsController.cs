using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KompJutr.Configuration;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.Services.Images;
using KompJutr.ViewModels.Products;
using Microsoft.AspNetCore.Http;

namespace KompJutr.Controllers;

public sealed class ProductsController(
    ApplicationDbContext dbContext,
    ProductImageService imageService) : Controller
{
    [AllowAnonymous]
    [HttpGet("izdelki")]
    [HttpGet("iskanje")]
    public async Task<IActionResult> Browse(
        string? q,
        int? categoryId,
        string sort = "newest",
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.IsActive);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var search = q.Trim().ToLower();
            query = query.Where(product =>
                product.Name.ToLower().Contains(search) ||
                product.Description.ToLower().Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(product => product.CategoryId == categoryId);
        }

        query = sort switch
        {
            "price-asc" => query.OrderBy(product => product.Price),
            "price-desc" => query.OrderByDescending(product => product.Price),
            "name" => query.OrderBy(product => product.Name),
            _ => query.OrderByDescending(product => product.CreatedAtUtc)
        };

        var model = new ProductBrowseViewModel
        {
            Search = q,
            CategoryId = categoryId,
            Sort = sort,
            Categories = await dbContext.Categories
                .AsNoTracking()
                .OrderBy(category => category.DisplayOrder)
                .ToListAsync(cancellationToken),
            Products = await query.ToListAsync(cancellationToken)
        };
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet("izdelki/{id:long}")]
    public async Task<IActionResult> Details(
        long id,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (product is null || !product.IsActive && !User.IsInRole(ApplicationRoles.Admin))
        {
            return NotFound();
        }

        var relatedProducts = await dbContext.Products
            .AsNoTracking()
            .Include(item => item.Category)
            .Where(item =>
                item.CategoryId == product.CategoryId &&
                item.Id != product.Id &&
                item.IsActive)
            .OrderByDescending(item => item.CreatedAtUtc)
            .Take(4)
            .ToListAsync(cancellationToken);

        return View(new ProductDetailsViewModel
        {
            Product = product,
            RelatedProducts = relatedProducts
        });
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpGet("administracija/izdelki/nov")]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new ProductFormViewModel();
        await AddCategoriesAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("administracija/izdelki/nov")]
    public async Task<IActionResult> Create(
        ProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        await ValidateCategoryAsync(model.CategoryId, cancellationToken);
        if (!ModelState.IsValid)
        {
            await AddCategoriesAsync(model, cancellationToken);
            return View(model);
        }

        string? imagePath = null;
        if (model.Image is not null)
        {
            imagePath = await TrySaveImageAsync(model.Image, cancellationToken);
            if (!ModelState.IsValid)
            {
                await AddCategoriesAsync(model, cancellationToken);
                return View(model);
            }
        }

        var product = new Product
        {
            Name = model.Name.Trim(),
            CategoryId = model.CategoryId,
            Description = model.Description.Trim(),
            Price = model.Price,
            StockQuantity = model.StockQuantity,
            ImagePath = imagePath,
            IsActive = model.IsActive,
            CreatedAtUtc = DateTime.UtcNow
        };
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);

        TempData["StatusMessage"] = "Izdelek je bil dodan.";
        return RedirectToAction(nameof(Details), new { product.Id });
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpGet("administracija/izdelki/{id:long}/uredi")]
    public async Task<IActionResult> Edit(
        long id,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            CategoryId = product.CategoryId,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CurrentImagePath = product.ImagePath
        };
        await AddCategoriesAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("administracija/izdelki/{id:long}/uredi")]
    public async Task<IActionResult> Edit(
        long id,
        ProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        await ValidateCategoryAsync(model.CategoryId, cancellationToken);
        if (!ModelState.IsValid)
        {
            model.CurrentImagePath = product.ImagePath;
            await AddCategoriesAsync(model, cancellationToken);
            return View(model);
        }

        var oldImagePath = product.ImagePath;
        if (model.Image is not null)
        {
            var newImagePath = await TrySaveImageAsync(model.Image, cancellationToken);
            if (!ModelState.IsValid)
            {
                model.CurrentImagePath = oldImagePath;
                await AddCategoriesAsync(model, cancellationToken);
                return View(model);
            }
            product.ImagePath = newImagePath;
        }

        product.Name = model.Name.Trim();
        product.CategoryId = model.CategoryId;
        product.Description = model.Description.Trim();
        product.Price = model.Price;
        product.StockQuantity = model.StockQuantity;
        product.IsActive = model.IsActive;
        await dbContext.SaveChangesAsync(cancellationToken);

        if (model.Image is not null)
        {
            imageService.Delete(oldImagePath);
        }

        TempData["StatusMessage"] = "Izdelek je bil posodobljen.";
        return RedirectToAction(nameof(Details), new { product.Id });
    }

    private async Task AddCategoriesAsync(
        ProductFormViewModel model,
        CancellationToken cancellationToken)
    {
        model.Categories = await dbContext.Categories
            .AsNoTracking()
            .OrderBy(category => category.DisplayOrder)
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToListAsync(cancellationToken);
    }

    private async Task ValidateCategoryAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Categories.AnyAsync(
                category => category.Id == categoryId,
                cancellationToken))
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.CategoryId),
                "Izberite veljavno kategorijo.");
        }
    }

    private async Task<string?> TrySaveImageAsync(
        IFormFile image,
        CancellationToken cancellationToken)
    {
        try
        {
            return await imageService.SaveAsync(image, cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(nameof(ProductFormViewModel.Image), exception.Message);
            return null;
        }
    }
}

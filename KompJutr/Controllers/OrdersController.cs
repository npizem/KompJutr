using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KompJutr.Configuration;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.Models.Enums;

namespace KompJutr.Controllers;

[Authorize]
public sealed class OrdersController(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet("narocila")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User)!;
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        ViewData["Admin"] = false;
        return View(orders);
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpGet("administracija/narocila")]
    public async Task<IActionResult> Admin(CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .Include(order => order.User)
            .OrderByDescending(order => order.CreatedAtUtc)
            .ToListAsync(cancellationToken);
        ViewData["Admin"] = true;
        return View("Index", orders);
    }

    [HttpGet("narocila/{id:long}")]
    public async Task<IActionResult> Details(
        long id,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User)!;
        var isAdmin = User.IsInRole(ApplicationRoles.Admin);
        var order = await dbContext.Orders
            .AsNoTracking()
            .Include(item => item.User)
            .Include(item => item.Items)
            .SingleOrDefaultAsync(
                item => item.Id == id && (item.UserId == userId || isAdmin),
                cancellationToken);
        ViewData["Admin"] = isAdmin;
        return order is null ? NotFound() : View(order);
    }

    [HttpPost("narocila/{id:long}/preklici")]
    public async Task<IActionResult> Cancel(
        long id,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User)!;
        var order = await dbContext.Orders
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .SingleOrDefaultAsync(
                item => item.Id == id && item.UserId == userId,
                cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (order.Status == OrderStatus.Pending)
        {
            SetCancelled(order);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("administracija/narocila/{id:long}/status")]
    public async Task<IActionResult> UpdateStatus(
        long id,
        OrderStatus status,
        CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders
            .Include(item => item.Items)
            .ThenInclude(item => item.Product)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (order is null)
        {
            return NotFound();
        }

        if (!Enum.IsDefined(status))
        {
            return BadRequest();
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            TempData["ErrorMessage"] = "Preklicanega naročila ni mogoče ponovno odpreti.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (status == OrderStatus.Cancelled)
        {
            SetCancelled(order);
        }
        else
        {
            order.Status = status;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Details), new { id });
    }

    private static void SetCancelled(Order order)
    {
        order.Status = OrderStatus.Cancelled;
        foreach (var item in order.Items.Where(item => item.Product is not null))
        {
            item.Product!.StockQuantity += item.Quantity;
        }
    }
}

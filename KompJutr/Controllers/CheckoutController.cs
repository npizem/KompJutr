using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.Services.Checkout;
using KompJutr.ViewModels.Checkout;

namespace KompJutr.Controllers;

[Authorize]
[Route("blagajna")]
public sealed class CheckoutController(
    CheckoutService checkoutService,
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await checkoutService.PrepareAsync(
            userManager.GetUserId(User)!,
            cancellationToken);
        if (model is null)
        {
            return RedirectToAction("Index", "Cart");
        }

        var user = await userManager.GetUserAsync(User);
        model.RecipientName = user?.DisplayName ?? string.Empty;
        return View(model);
    }

    [HttpPost("")]
    public async Task<IActionResult> Index(
        CheckoutViewModel model,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User)!;
        var prepared = await checkoutService.PrepareAsync(userId, cancellationToken);
        if (prepared is null)
        {
            return RedirectToAction("Index", "Cart");
        }

        model.Items = prepared.Items;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var (order, error) = await checkoutService.PlaceAsync(
            userId,
            model,
            cancellationToken);
        if (order is null)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        return RedirectToAction(nameof(Confirmation), new { orderId = order.Id });
    }

    [HttpGet("potrditev/{orderId:long}")]
    public async Task<IActionResult> Confirmation(
        long orderId,
        CancellationToken cancellationToken)
    {
        var userId = userManager.GetUserId(User)!;
        var order = await dbContext.Orders
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.Id == orderId && item.UserId == userId,
                cancellationToken);
        return order is null ? NotFound() : View(order);
    }
}

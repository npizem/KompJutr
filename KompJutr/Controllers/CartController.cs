using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using KompJutr.Models.Entities;
using KompJutr.Services.Cart;

namespace KompJutr.Controllers;

[Authorize]
[Route("kosarica")]
public sealed class CartController(
    CartService cartService,
    UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = await cartService.GetAsync(
            userManager.GetUserId(User)!,
            cancellationToken);
        return View(model);
    }

    [HttpPost("dodaj/{productId:long}")]
    public async Task<IActionResult> Add(
        long productId,
        int quantity = 1,
        string? returnUrl = null,
        CancellationToken cancellationToken = default)
    {
        var error = await cartService.AddAsync(
            userManager.GetUserId(User)!,
            productId,
            quantity,
            cancellationToken);
        TempData[error is null ? "StatusMessage" : "ErrorMessage"] =
            error ?? "Izdelek je dodan v košarico.";

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost("posodobi/{itemId:long}")]
    public async Task<IActionResult> Update(
        long itemId,
        int quantity,
        CancellationToken cancellationToken)
    {
        await cartService.UpdateAsync(
            userManager.GetUserId(User)!,
            itemId,
            quantity,
            cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("odstrani/{itemId:long}")]
    public async Task<IActionResult> Remove(
        long itemId,
        CancellationToken cancellationToken)
    {
        await cartService.RemoveAsync(
            userManager.GetUserId(User)!,
            itemId,
            cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("izprazni")]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        await cartService.ClearAsync(
            userManager.GetUserId(User)!,
            cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}

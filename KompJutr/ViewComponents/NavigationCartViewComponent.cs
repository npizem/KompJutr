using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using KompJutr.Models.Entities;
using KompJutr.Services.Cart;

namespace KompJutr.ViewComponents;

public sealed class NavigationCartViewComponent(
    CartService cartService,
    UserManager<ApplicationUser> userManager) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = userManager.GetUserId(HttpContext.User);
        var count = userId is null ? 0 : await cartService.CountAsync(userId);
        return View(count);
    }
}

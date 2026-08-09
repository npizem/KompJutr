using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KompJutr.Data;
using KompJutr.Models;
using KompJutr.ViewModels.Home;
using Microsoft.AspNetCore.Http;

namespace KompJutr.Controllers;

[AllowAnonymous]
public class HomeController(ApplicationDbContext dbContext) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var productsByCategory = await dbContext.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Where(product => product.IsActive)
            .OrderBy(product => product.Category.DisplayOrder)
            .ThenByDescending(product => product.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var model = new HomeViewModel
        {
            Categories = await dbContext.Categories
                .AsNoTracking()
                .Include(category => category.Products.Where(product => product.IsActive))
                .OrderBy(category => category.DisplayOrder)
                .ToListAsync(cancellationToken),
            FeaturedProducts = productsByCategory
                .GroupBy(product => product.CategoryId)
                .Select(group => group.First())
                .Take(8)
                .ToList()
        };
        return View(model);
    }

    [Route("zasebnost")]
    public IActionResult Privacy() => View();

    [Route("napaka")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => ShowError(StatusCodes.Status500InternalServerError);

    [Route("napaka/{statusCode:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatusCodeError(int statusCode) => ShowError(statusCode);

    private IActionResult ShowError(int statusCode)
    {
        Response.StatusCode = statusCode;
        var model = new ErrorViewModel
        {
            StatusCode = statusCode,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        return statusCode == StatusCodes.Status404NotFound
            ? View("NotFound", model)
            : View("Error", model);
    }
}

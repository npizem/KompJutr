using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.ViewModels.Cart;

namespace KompJutr.Services.Cart;

public sealed class CartService(ApplicationDbContext dbContext)
{
    public async Task<CartViewModel> GetAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var items = await dbContext.CartItems
            .AsNoTracking()
            .Where(item => item.UserId == userId)
            .OrderBy(item => item.Id)
            .Select(item => new CartItemViewModel
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                ImagePath = item.Product.ImagePath,
                Price = item.Product.Price,
                Quantity = item.Quantity,
                StockQuantity = item.Product.StockQuantity,
                IsAvailable = item.Product.IsActive &&
                              item.Quantity <= item.Product.StockQuantity
            })
            .ToListAsync(cancellationToken);

        return new CartViewModel { Items = items };
    }

    public async Task<string?> AddAsync(
        string userId,
        long productId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        if (quantity < 1)
        {
            return "Količina mora biti najmanj 1.";
        }

        var product = await dbContext.Products.FindAsync([productId], cancellationToken);
        if (product is null || !product.IsActive)
        {
            return "Izdelek ni na voljo.";
        }

        var item = await dbContext.CartItems.SingleOrDefaultAsync(
            cartItem => cartItem.UserId == userId && cartItem.ProductId == productId,
            cancellationToken);
        var newQuantity = quantity + (item?.Quantity ?? 0);
        if (newQuantity > product.StockQuantity)
        {
            return "Na zalogi ni dovolj izdelkov.";
        }

        if (item is null)
        {
            dbContext.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            });
        }
        else
        {
            item.Quantity = newQuantity;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return null;
    }

    public async Task UpdateAsync(
        string userId,
        long itemId,
        int quantity,
        CancellationToken cancellationToken = default)
    {
        var item = await dbContext.CartItems
            .Include(cartItem => cartItem.Product)
            .SingleOrDefaultAsync(
                cartItem => cartItem.Id == itemId && cartItem.UserId == userId,
                cancellationToken);
        if (item is null)
        {
            return;
        }

        if (quantity <= 0 || item.Product.StockQuantity == 0)
        {
            dbContext.CartItems.Remove(item);
        }
        else
        {
            item.Quantity = Math.Min(quantity, item.Product.StockQuantity);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(
        string userId,
        long itemId,
        CancellationToken cancellationToken = default)
    {
        var item = await dbContext.CartItems.SingleOrDefaultAsync(
            cartItem => cartItem.Id == itemId && cartItem.UserId == userId,
            cancellationToken);
        if (item is not null)
        {
            dbContext.CartItems.Remove(item);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task ClearAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var items = await dbContext.CartItems
            .Where(item => item.UserId == userId)
            .ToListAsync(cancellationToken);
        dbContext.CartItems.RemoveRange(items);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> CountAsync(string userId)
    {
        return await dbContext.CartItems
            .Where(item => item.UserId == userId)
            .SumAsync(item => (int?)item.Quantity) ?? 0;
    }
}

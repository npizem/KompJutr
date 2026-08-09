using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using KompJutr.Data;
using KompJutr.Models.Entities;
using KompJutr.ViewModels.Checkout;

namespace KompJutr.Services.Checkout;

public sealed class CheckoutService(
    ApplicationDbContext dbContext,
    Services.Cart.CartService cartService)
{
    public async Task<CheckoutViewModel?> PrepareAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var cart = await cartService.GetAsync(userId, cancellationToken);
        if (cart.Items.Count == 0)
        {
            return null;
        }

        return new CheckoutViewModel { Items = cart.Items };
    }

    public async Task<(Order? Order, string? Error)> PlaceAsync(
        string userId,
        CheckoutViewModel input,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        var cartItems = await dbContext.CartItems
            .Include(item => item.Product)
            .Where(item => item.UserId == userId)
            .ToListAsync(cancellationToken);

        if (cartItems.Count == 0)
        {
            return (null, "Košarica je prazna.");
        }

        foreach (var item in cartItems)
        {
            if (!item.Product.IsActive || item.Quantity > item.Product.StockQuantity)
            {
                return (null, $"Izdelek {item.Product.Name} ni več na voljo v izbrani količini.");
            }
        }

        var order = new Order
        {
            OrderNumber = $"KMP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..21].ToUpperInvariant(),
            UserId = userId,
            RecipientName = input.RecipientName.Trim(),
            StreetAddress = input.StreetAddress.Trim(),
            PostalCode = input.PostalCode.Trim(),
            City = input.City.Trim(),
            PhoneNumber = input.PhoneNumber.Trim(),
            Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            Total = cartItems.Sum(item => item.Product.Price * item.Quantity)
        };

        foreach (var cartItem in cartItems)
        {
            order.Items.Add(new OrderItem
            {
                ProductId = cartItem.ProductId,
                ProductName = cartItem.Product.Name,
                UnitPrice = cartItem.Product.Price,
                Quantity = cartItem.Quantity,
                ImagePath = cartItem.Product.ImagePath
            });
            cartItem.Product.StockQuantity -= cartItem.Quantity;
        }

        dbContext.Orders.Add(order);
        dbContext.CartItems.RemoveRange(cartItems);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (transaction is not null)
        {
            await transaction.CommitAsync(cancellationToken);
        }

        return (order, null);
    }
}

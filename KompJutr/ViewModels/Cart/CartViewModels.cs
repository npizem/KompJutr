using System.Collections.Generic;
using System.Linq;

namespace KompJutr.ViewModels.Cart;

public sealed class CartViewModel
{
    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Total => Items.Sum(item => item.Price * item.Quantity);
}

public sealed class CartItemViewModel
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public bool IsAvailable { get; set; }
}

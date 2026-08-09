using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using KompJutr.Models.Enums;

namespace KompJutr.ViewModels.Administration;

public sealed class AdminDashboardViewModel
{
    public int Products { get; set; }
    public int Orders { get; set; }
    public int Users { get; set; }
    public decimal Revenue { get; set; }
    public IReadOnlyList<RecentOrderViewModel> RecentOrders { get; set; } = [];
}

public sealed class RecentOrderViewModel
{
    public long Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class CategoryFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Vnesite ime kategorije.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(80)]
    public string? IconName { get; set; }

    [Range(0, 1_000)]
    public int DisplayOrder { get; set; }
}

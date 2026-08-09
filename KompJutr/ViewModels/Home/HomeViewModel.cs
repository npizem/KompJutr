using System.Collections.Generic;
using KompJutr.Models.Entities;

namespace KompJutr.ViewModels.Home;

public sealed class HomeViewModel
{
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<Product> FeaturedProducts { get; set; } = [];
}

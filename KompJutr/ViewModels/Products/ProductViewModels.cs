using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using KompJutr.Models.Entities;

namespace KompJutr.ViewModels.Products;

public sealed class ProductBrowseViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string Sort { get; set; } = "newest";
    public IReadOnlyList<Category> Categories { get; set; } = [];
    public IReadOnlyList<Product> Products { get; set; } = [];
}

public sealed class ProductDetailsViewModel
{
    public Product Product { get; set; } = null!;
    public IReadOnlyList<Product> RelatedProducts { get; set; } = [];
}

public sealed class ProductFormViewModel
{
    public long? Id { get; set; }

    [Required(ErrorMessage = "Vnesite ime izdelka.")]
    [StringLength(160)]
    [Display(Name = "Ime")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Izberite kategorijo.")]
    [Display(Name = "Kategorija")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vnesite opis.")]
    [StringLength(5_000, MinimumLength = 10)]
    [Display(Name = "Opis")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1_000_000, ErrorMessage = "Cena mora biti med 0 in 1.000.000.")]
    [Display(Name = "Cena")]
    public decimal Price { get; set; }

    [Range(0, 100_000)]
    [Display(Name = "Zaloga")]
    public int StockQuantity { get; set; }

    [Display(Name = "Izdelek je aktiven")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Slika")]
    public IFormFile? Image { get; set; }

    public string? CurrentImagePath { get; set; }
    public IReadOnlyList<SelectListItem> Categories { get; set; } = [];
}

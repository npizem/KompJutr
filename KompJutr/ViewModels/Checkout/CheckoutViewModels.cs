using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using KompJutr.ViewModels.Cart;

namespace KompJutr.ViewModels.Checkout;

public sealed class CheckoutViewModel
{
    [Required(ErrorMessage = "Vnesite ime prejemnika.")]
    [StringLength(150)]
    public string RecipientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite naslov.")]
    [StringLength(200)]
    public string StreetAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite poštno številko.")]
    [StringLength(20)]
    public string PostalCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite kraj.")]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite telefonsko številko.")]
    [Phone]
    [StringLength(40)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(1_000)]
    public string? Note { get; set; }

    public IReadOnlyList<CartItemViewModel> Items { get; set; } = [];
    public decimal Total => Items.Sum(item => item.Price * item.Quantity);
}

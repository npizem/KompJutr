using System.ComponentModel.DataAnnotations;

namespace KompJutr.ViewModels.Account;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Vnesite e-poštni naslov.")]
    [EmailAddress(ErrorMessage = "Vnesite veljaven e-poštni naslov.")]
    [Display(Name = "E-poštni naslov")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite geslo.")]
    [DataType(DataType.Password)]
    [Display(Name = "Geslo")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ostani prijavljen")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

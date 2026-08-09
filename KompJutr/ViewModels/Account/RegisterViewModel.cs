using System.ComponentModel.DataAnnotations;

namespace KompJutr.ViewModels.Account;

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Vnesite prikazno ime.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Prikazno ime mora vsebovati od 2 do 100 znakov.")]
    [Display(Name = "Prikazno ime")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite e-poštni naslov.")]
    [EmailAddress(ErrorMessage = "Vnesite veljaven e-poštni naslov.")]
    [StringLength(256)]
    [Display(Name = "E-poštni naslov")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vnesite geslo.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Geslo mora vsebovati najmanj 8 znakov.")]
    [DataType(DataType.Password)]
    [Display(Name = "Geslo")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ponovite geslo.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Gesli se ne ujemata.")]
    [Display(Name = "Ponovitev gesla")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

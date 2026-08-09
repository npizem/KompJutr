using System.ComponentModel.DataAnnotations;

namespace KompJutr.Models.Enums;

public enum OrderStatus
{
    [Display(Name = "Čaka na obdelavo")]
    Pending,

    [Display(Name = "V obdelavi")]
    Processing,

    [Display(Name = "Poslano")]
    Shipped,

    [Display(Name = "Zaključeno")]
    Completed,

    [Display(Name = "Preklicano")]
    Cancelled
}

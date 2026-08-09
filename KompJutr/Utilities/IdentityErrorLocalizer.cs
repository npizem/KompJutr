using Microsoft.AspNetCore.Identity;

namespace KompJutr.Utilities;

public static class IdentityErrorLocalizer
{
    public static string Localize(IdentityError error) => error.Code switch
    {
        "DuplicateEmail" or "DuplicateUserName" => "Račun s tem e-poštnim naslovom že obstaja.",
        "PasswordTooShort" => "Geslo je prekratko.",
        "PasswordRequiresDigit" => "Geslo mora vsebovati vsaj eno številko.",
        "PasswordRequiresLower" => "Geslo mora vsebovati vsaj eno malo črko.",
        "PasswordRequiresUpper" => "Geslo mora vsebovati vsaj eno veliko črko.",
        "PasswordRequiresNonAlphanumeric" => "Geslo mora vsebovati vsaj en poseben znak.",
        "InvalidEmail" or "InvalidUserName" => "E-poštni naslov ni veljaven.",
        _ => "Podatkov ni bilo mogoče shraniti. Preverite vnos in poskusite znova."
    };
}

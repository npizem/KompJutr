namespace KompJutr.Models.Enums;

public static class EnumLabelExtensions
{
    public static string ToSlovenianLabel(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Čaka na obdelavo",
        OrderStatus.Processing => "V obdelavi",
        OrderStatus.Shipped => "Poslano",
        OrderStatus.Completed => "Zaključeno",
        OrderStatus.Cancelled => "Preklicano",
        _ => status.ToString()
    };
}

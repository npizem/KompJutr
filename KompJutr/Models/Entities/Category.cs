using System.Collections.Generic;

namespace KompJutr.Models.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? IconName { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}

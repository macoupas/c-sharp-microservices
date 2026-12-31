namespace Catalog.API.Model;

public class CatalogType(string type)
{
    public int Id { get; set; }

    [Required]
    public string Type { get; set; } = type;
}

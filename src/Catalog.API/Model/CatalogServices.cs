namespace Catalog.API.Model;

public class CatalogServices(CatalogContext catalogContext, ILogger<CatalogServices> logger)
{
    public CatalogContext CatalogContext { get; set; } = catalogContext;
    public ILogger<CatalogServices> Logger { get; } = logger;

}

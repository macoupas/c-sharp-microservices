
using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API
{
    public static class CatalogApi
    {
        private const int MaxPageSize = 100;

        public static IEndpointRouteBuilder MapCatalogApi(this IEndpointRouteBuilder app)
        {
            var versionnedApi = app.NewVersionedApi("Catalog");
            var api = versionnedApi.MapGroup("/api/catalog").HasApiVersion(1.0);
            
            api.MapGet("/items", GetAllCatalogItems)
                .WithName("ListItems")
                .WithSummary("List all catalog items")
                .WithDescription("Get a paginated list of catalog items")
                .WithTags("Items")
                .ProducesProblem(StatusCodes.Status500InternalServerError);
            
            return app;
        }

        public static async Task<Results<Ok<PaginatedItems<CatalogItem>>, ValidationProblem>> GetAllCatalogItems(
            [AsParameters] PaginationRequest paginationRequest,
            [AsParameters] CatalogServices catalogServices,
            CancellationToken cancellationToken)
        {
            var pageSize = paginationRequest.PageSize;
            var pageIndex = paginationRequest.PageIndex;
            var errors = new Dictionary<string, string[]>();

            if (pageSize is < 1 or > MaxPageSize)
            {
                errors["pageSize"] = [$"pageSize must be between 1 and {MaxPageSize}."];
            }

            if (pageIndex < 0)
            {
                errors["pageIndex"] = ["pageIndex must be 0 or greater."];
            }
            else if ((long)pageSize * pageIndex > int.MaxValue)
            {
                errors["pageIndex"] = ["pageIndex is too large."];
            }

            if (errors.Count > 0)
            {
                return TypedResults.ValidationProblem(errors);
            }

            var root = (IQueryable<CatalogItem>)catalogServices.CatalogContext.CatalogItems;

            var totalItems = await root.LongCountAsync(cancellationToken);

            var itemsOnPage = await root
                .Include(ci => ci.CatalogBrand)
                .OrderBy(c => c.Name)
                .Skip(pageSize * pageIndex)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return TypedResults.Ok(new PaginatedItems<CatalogItem>(pageIndex, pageSize, totalItems, itemsOnPage));
        }
    }
}

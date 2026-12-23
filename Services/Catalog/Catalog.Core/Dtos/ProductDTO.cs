namespace Catalog.Core.Dtos
{
    public record ProductDTO(
    Guid Id,
    string Name,
    string Description,
    BrandDTO Brands,
    TypeDTO Types,
    string ImageName,
    string ImagePath,
    decimal Price,
    int GSTCost,
    decimal TotalPrice
    );

}

using Catalog.Core.Dtos;
using MediatR;

namespace Catalog.Application.Queries
{
    public record GetProductByBrandIDQuery(Guid brandID) : IRequest<List<ProductDTO>>
    {
    }
}

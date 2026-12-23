using Catalog.Core.Dtos;
using MediatR;

namespace Catalog.Application.Queries
{
    public record GetAllProductQuery() : IRequest<List<ProductDTO>>
    {
    }
}

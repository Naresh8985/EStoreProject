using Catalog.Core.Dtos;
using MediatR;

namespace Catalog.Application.Queries
{
    public record GetBrandbyIDQuery(Guid Id) 
        : IRequest<BrandDTO>
    {
    }
}

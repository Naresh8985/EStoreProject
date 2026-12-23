using MediatR;
using Catalog.Core.Dtos;

namespace Catalog.Application.Commands
{
    public record UpdateBrandCommand(UpdateBrandDTO UpdateBrandDTO)
        : IRequest<bool>
    {
    }
}

using Catalog.Core.Dtos;
using MediatR;


namespace Catalog.Application.Commands
{
    public record CreateBrandCommand(CreateBrandDTO CreateBrandDTO)
        : IRequest<bool>
    {

    }
}

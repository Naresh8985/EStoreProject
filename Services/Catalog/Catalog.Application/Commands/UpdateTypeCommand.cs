using Catalog.Core.Dtos;
using MediatR;

namespace Catalog.Application.Commands
{
    public record UpdateTypeCommand(UpdateTypeDTO UpdateTypeDTO)
        :IRequest<bool>
    {
    }
}

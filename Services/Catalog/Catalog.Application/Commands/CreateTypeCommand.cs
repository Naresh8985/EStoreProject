using MediatR;

namespace Catalog.Application.Commands
{
    public record CreateTypeCommand(string Name)
        :IRequest<bool>
    {
    }
}

using MediatR;

namespace Basket.Application.Commands
{
    public record DeleteBasketCommand(string UserName):
        IRequest<bool>
    {
    }
}

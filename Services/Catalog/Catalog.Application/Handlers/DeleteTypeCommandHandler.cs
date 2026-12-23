using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class DeleteTypeCommandHandler
        : IRequestHandler<DeleteTypeCommand, bool>
    {

        private readonly TypeRepository _typeRepository;
        public DeleteTypeCommandHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }
        public async Task<bool> Handle(DeleteTypeCommand request, CancellationToken cancellationToken)
        {
            TypeModel? typeModel = await this._typeRepository.Types.Where(b => b.ID == request.Id)
                .FirstOrDefaultAsync();

            if (typeModel is null)
            {
                throw new Exception($"Type with Id{request.Id}not found.");
            }

            this._typeRepository.Types.Remove(typeModel);
            await this._typeRepository.SaveChangesAsync();

            return true;
        }
    }
}

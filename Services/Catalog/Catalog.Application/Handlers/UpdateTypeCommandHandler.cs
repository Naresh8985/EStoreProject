using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class UpdateTypeCommandHandler
        : IRequestHandler<UpdateTypeCommand, bool>
    {
        private readonly TypeRepository _typeRepository;

        public UpdateTypeCommandHandler(TypeRepository typeRepository)
        {
            this._typeRepository = typeRepository;
        }
        public async Task<bool> Handle(UpdateTypeCommand request, CancellationToken cancellationToken)
        {
            TypeModel typeModel = new TypeModel
             
            {
                ID = request.UpdateTypeDTO.Id,
                Name = request.UpdateTypeDTO.Name
            };

            this._typeRepository.Update(typeModel);
            this._typeRepository.SaveChanges();

            return true;
        }

    }
}

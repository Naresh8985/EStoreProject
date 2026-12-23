using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class CreateTypeCommandHandler
        : IRequestHandler<CreateTypeCommand, bool>
    {
        private readonly TypeRepository _typeRepository;

        public CreateTypeCommandHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }

        public async Task<bool> Handle(CreateTypeCommand request, CancellationToken cancellationToken)
        {
            TypeModel typeModel = new TypeModel()
            {
                ID = Guid.NewGuid(),
                Name = request.Name
            };


            this._typeRepository.Types.Add(typeModel);
            this._typeRepository.SaveChanges();

            return true;

        }
    }
}

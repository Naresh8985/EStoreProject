using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetTypeByIDQueryHandler : IRequestHandler<GetTypeByIDQuery, TypeDTO>
    {
        private readonly TypeRepository _typeRepository;

        public GetTypeByIDQueryHandler(TypeRepository typeRepository)
        {
            this._typeRepository = typeRepository;
        }
        public Task<TypeDTO> Handle(GetTypeByIDQuery request, CancellationToken cancellationToken)
        {
            TypeModel? typeModel = this._typeRepository.Types.Where(e => e.ID == request.Id).FirstOrDefault();
            
            if(typeModel is null || string.IsNullOrWhiteSpace(typeModel.Name))
            {
                throw new ArgumentException($"Type With ID{request.Id} not found");
            }

            return Task.FromResult(new TypeDTO
                (
                typeModel.ID,
                typeModel.Name
                ));
        }
    }
}

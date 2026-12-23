using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Infrastructure;
using Catalog.Core.Models;
using Catalog.Application.Mappers;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Handlers
{
    public class GetAllTypeQueryHandler
        : IRequestHandler<GetAllTypeQuery, List<TypeDTO>>
    {
        private readonly TypeRepository _typeRepository;

        public GetAllTypeQueryHandler(TypeRepository typeRepository)
        {
            _typeRepository = typeRepository;
        }

        public async Task<List<TypeDTO>> Handle(GetAllTypeQuery request, 
            CancellationToken cancellationToken)
        {
            List<TypeModel> typeModels
                  = await this._typeRepository.Types.ToListAsync();

            return typeModels.ToTypeList();
            
        }
    }
}

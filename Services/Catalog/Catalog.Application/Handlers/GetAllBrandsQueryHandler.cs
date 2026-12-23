using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Microsoft.EntityFrameworkCore;
using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetAllBrandsQueryHandler :
        IRequestHandler<GetAllBrandsQuery, List<BrandDTO>>
    {
        private readonly BrandRepository _brandRepository;

        public GetAllBrandsQueryHandler(BrandRepository brandRepository)
        {
            _brandRepository=brandRepository;
        }

        public async Task<List<BrandDTO>> Handle(GetAllBrandsQuery request,
            CancellationToken cancellationToken)
        {
           List<BrandModel> brands
                = await this._brandRepository.Brands.ToListAsync();

            return brands.ToMapper();
        }
    }
}

using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetBrandbyIDQueryHandler
        : IRequestHandler<GetBrandbyIDQuery, BrandDTO>
    {
        private readonly BrandRepository _brandRepository;

        public GetBrandbyIDQueryHandler(BrandRepository brandRepository)
        {
            this._brandRepository = brandRepository;
        }
        public Task<BrandDTO> Handle(GetBrandbyIDQuery request, CancellationToken cancellationToken)
        {
            BrandModel? brandModel
                = this._brandRepository.Brands.Where(b => b.Id == request.Id).FirstOrDefault();
            if (brandModel is null)
                throw new Exception("Brand not found");

            return Task.FromResult(new BrandDTO(brandModel.Id, brandModel.Name));

        }
    }
}

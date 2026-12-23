using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class CreateBrandCommandHandler
        : IRequestHandler<CreateBrandCommand, bool>
    {
        public CreateBrandCommandHandler(BrandRepository brandRepository)
        {
            _brandRepository = brandRepository;

        }

        private readonly BrandRepository _brandRepository;

        public async Task<bool> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
        {
            BrandModel brandModel = new BrandModel
            {
                Id = Guid.NewGuid(),
                Name = request.CreateBrandDTO.Name,
            };

            this._brandRepository.Brands.Add(brandModel);
            await this._brandRepository.SaveChangesAsync();

            return true;
        }
    }
}

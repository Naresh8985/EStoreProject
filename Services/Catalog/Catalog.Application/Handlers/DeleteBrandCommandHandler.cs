using Catalog.Application.Commands;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class DeleteBrandCommandHandler
        : IRequestHandler<DeleteBrandCommand, bool>
    {
        private readonly BrandRepository _brandRepository;

        public DeleteBrandCommandHandler(BrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }
        public  async Task<bool> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
        {
            BrandModel? brandModel =
                await this._brandRepository.Brands.
                Where(b => b.Id == request.Id).FirstOrDefaultAsync();

            if (brandModel is null)
            {
                return false;
            }

            this._brandRepository.Brands.Remove(brandModel);
            this._brandRepository.SaveChanges();

            return true;

        }
    }
}

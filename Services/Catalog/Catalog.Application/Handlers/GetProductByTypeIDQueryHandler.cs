
using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Catalog.Application.Mappers;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductByTypeIDQueryHandler
        : IRequestHandler<GetProductByTypeIDQuery, List<ProductDTO>>
    {
        private readonly ProductRepository productRepository;
        private readonly BrandRepository brandRepository;
        private readonly TypeRepository typeRepository;

        public GetProductByTypeIDQueryHandler(
            ProductRepository productRepository,
            BrandRepository brandRepository,
            TypeRepository typeRepository)
        {
            this.productRepository = productRepository;
            this.brandRepository = brandRepository;
            this.typeRepository = typeRepository;
        }

        public Task<List<ProductDTO>> Handle(
            GetProductByTypeIDQuery request,
            CancellationToken cancellationToken)
        {
            List<ProductModel> productModels =
                this.productRepository.Products
                    .Where(p => p.TypeId == request.typeID)
                    .ToList();

            if (productModels.Count == 0)
            {
                return Task.FromResult(new List<ProductDTO>());
            }

            List<ProductListModel> productListModels =
                new List<ProductListModel>();

            foreach (var productModel in productModels)
            {
                ProductListModel productListModel =
                    new ProductListModel
                    {
                        Id = productModel.Id,
                        ProductName = productModel.ProductName,
                        ProductDescription = productModel.ProductDescription,

                        Brands = this.brandRepository.Brands
                            .FirstOrDefault(
                                b => b.Id == productModel.BrandId),

                        Types = this.typeRepository.Types
                            .FirstOrDefault(
                                t => t.ID == productModel.TypeId),

                        ImageName = productModel.ImageName,
                        ImagePath = productModel.ImagePath,
                        ProductCost = productModel.ProductCost,
                        GST = productModel.GST,
                        TotalProductCost = productModel.TotalProductCost
                    };

                productListModels.Add(productListModel);
            }

            return Task.FromResult(
                productListModels.ToProductDTOList());
        }
    }
}

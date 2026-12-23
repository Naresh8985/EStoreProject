using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetAllProductQueryHandler
        : IRequestHandler<GetAllProductQuery, List<ProductDTO>>
    {
        private readonly ProductRepository _productRepository;
        private readonly BrandRepository _brandRepository;
        private readonly TypeRepository _typeRepository;

        public GetAllProductQueryHandler(ProductRepository productRepository, BrandRepository brandRepository, TypeRepository typeRepository)
        {
            this._productRepository = productRepository;
            this._brandRepository = brandRepository;
            this._typeRepository = typeRepository;
        }
        public Task<List<ProductDTO>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            List<ProductModel> productModels
                = this._productRepository.Products.ToList();

            if(productModels ==null || productModels.Count == 0)
            {
                return Task.FromResult(new List<ProductDTO>());
            }

            List<ProductListModel> productListModels = new List<ProductListModel>();

            foreach(var productModel in productModels)
            {
                BrandModel? brandModel = this._brandRepository.Brands
                    .FirstOrDefault(b => b.Id == productModel.BrandId);
                TypeModel? typeModel = this._typeRepository.Types.
                    FirstOrDefault(t => t.ID == productModel.TypeId);
                ProductListModel productListModel = new ProductListModel
                {
                    Id = productModel.Id,
                    ProductName = productModel.ProductName,
                    ProductDescription = productModel.ProductDescription,
                    Brands = brandModel,
                    Types = typeModel,
                    ImageName = productModel.ImageName,
                    ImagePath = productModel.ImagePath,
                    ProductCost = productModel.ProductCost,
                    GST = productModel.GST,
                    TotalProductCost = productModel.TotalProductCost
                };

                productListModels.Add(productListModel);
            }
            return Task.FromResult(productListModels.ToProductDTOList());
        }

        
    }
}

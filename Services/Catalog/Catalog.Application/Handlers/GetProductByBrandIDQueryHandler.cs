using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Catalog.Infrastructure;
using Catalog.Application.Mappers;
using MediatR;

namespace Catalog.Application.Handlers
{
    public class GetProductByBrandIDQueryHandler : IRequestHandler<GetProductByBrandIDQuery, List<ProductDTO>>
    {
        private readonly ProductRepository _productRepository;
        private readonly BrandRepository _brandRepository;
        private readonly TypeRepository _typeRepository;

        public GetProductByBrandIDQueryHandler(ProductRepository productRepository,BrandRepository brandRepository, TypeRepository typeRepository)
        {
            this._productRepository = productRepository;
            this._brandRepository = brandRepository;
            this._typeRepository = typeRepository;
        }
        public async Task<List<ProductDTO>> Handle(GetProductByBrandIDQuery request, CancellationToken cancellationToken)
        {
            List<ProductModel> productModels
                = this._productRepository.Products.
                Where(p => p.BrandId == request.brandID)
                .ToList();

            if(productModels == null || productModels.Count == 0)
            {
                return await Task.FromResult(new List<ProductDTO>());
            }

            List<ProductListModel> productListModels = new List<ProductListModel>();

            foreach (var productModel in productModels)
            {
                ProductListModel productListModel = new ProductListModel
                {
                    Id = productModel.Id,
                    ProductName = productModel.ProductName,
                    ProductDescription = productModel.ProductDescription,
                    Brands = this._brandRepository.Brands.Where(b => b.Id == productModel.BrandId).
                    FirstOrDefault(),
                    Types = this._typeRepository.Types.Where(t => t.ID == productModel.TypeId).FirstOrDefault(),
                    ImageName = productModel.ImageName,
                    ImagePath = productModel.ImagePath,
                    ProductCost = productModel.ProductCost,
                    GST = productModel.GST,
                    TotalProductCost = productModel.TotalProductCost 
                };
                productListModels.Add(productListModel);

                              
            }
            return productListModels.ToProductDTOList();



        }




        
    }
}

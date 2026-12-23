using Catalog.Core.Dtos;
using Catalog.Core.Models;
using Microsoft.Identity.Client;
using System.Linq;

namespace Catalog.Application.Mappers
{
    public static  class ProductMappers
    {

        public static List<ProductDTO> ToProductDTOList(
     this List<ProductListModel> productModel)
        {
            return productModel
                .Select(product => product.ToProductDTO())
                .ToList();
        }
        public static ProductDTO ToProductDTO(this ProductListModel productModel)
        {
            return new ProductDTO(
                productModel.Id,
                productModel.ProductName,
                productModel.ProductDescription,
                productModel.Brands?.ToBrandDTO(),
                productModel.Types?.ToTypeDTO(),
                productModel.ImageName,
                productModel.ImagePath,
                productModel.ProductCost,
                productModel.GST,
                productModel.TotalProductCost
                );
        }

        public static BrandDTO ToBrandDTO(this BrandModel brandModel)
        {
            return new BrandDTO(
                brandModel.Id,
                brandModel.Name);
        }


        public static TypeDTO ToTypeDTO(this TypeModel typeModel)
        {
            return new TypeDTO(
                typeModel.ID,
                typeModel.Name);
        }
    }
}

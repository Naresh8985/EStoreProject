using EStoreModel.Models.Products;

namespace EStoreModel.ServiceContracts
{
    public interface IProductService
    {
        List<ProductListModel>GetAllProducts();

        Task CreateProductAsync(CreateProductModel createProductModel);

        void DeleteProduct(Guid Id);

        UpdateProductModel GetProductModelById(Guid Id);

        UpdateProductModel GetProductById(Guid id);

       Task UpdateProduct(UpdateProductModel updateProductModel);
    }
}

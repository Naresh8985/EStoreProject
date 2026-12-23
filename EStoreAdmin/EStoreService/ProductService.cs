using EStoreModel.Models.Products;
using EStoreModel.ServiceContracts;
using EStoreRepository;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace EStoreService
{
    public class ProductService : IProductService
    {
        private readonly ProductRepository _productRepository;
        private readonly IAzureBlobService _azureBlobService;
        private readonly IBrandService _brandService;
        private readonly ITypeService _typeService;

        public ProductService(ProductRepository productRepository,
            IAzureBlobService azureBlobService, 
            IBrandService brandService,
            ITypeService typeService)
        {
            _productRepository = productRepository;
            _azureBlobService = azureBlobService;
            this._brandService = brandService;
            this._typeService = typeService;
        }

        public async Task CreateProductAsync(CreateProductModel createProductModel)
        {
            string ImageUrl=string.Empty;
            string ImageName=string.Empty;

            if (createProductModel.UploadImage != null)
            {
                (ImageUrl, ImageName) =
                     await this._azureBlobService.UploadImageAsync(createProductModel.UploadImage);
            }

            ProductModel productModel = new ProductModel()
            {   Id = Guid.NewGuid(),
                ProductName = createProductModel.ProductName,
                ProductDescription = createProductModel.ProductDescription,
                BrandId = createProductModel.BrandId,
                TypeId = createProductModel.TypeId,
                ProductCost = createProductModel.ProductCost,
                ImagePath = ImageUrl,
                ImageName = ImageName,
                GST = 18,
                TotalProductCost =CalculateGST(createProductModel.ProductCost,18)
            };

            this._productRepository.Prodcuts.Add(productModel);
            await this._productRepository.SaveChangesAsync();
        }

        private decimal CalculateGST(int productCost, int GST)
        {
            decimal totalAmount = productCost + (productCost * GST / 100);
            return totalAmount;
        }

        public List<ProductListModel> GetAllProducts()
        {
            List<ProductListModel>? productListModels = null;
            List<ProductModel> products =
                this._productRepository.Prodcuts.ToList();
            

            if (products != null)
            {
                productListModels = new List<ProductListModel>();

                foreach(ProductModel productModel in products)
                {
                    productListModels.Add(new ProductListModel()
                    {
                        Id = productModel.Id,
                        ProductName = productModel.ProductName,
                        ProductDescription = productModel.ProductDescription,
                        ImagePath = productModel.ImagePath,
                        BrandName = productModel.BrandId.ToString(),
                        TypeName = productModel.TypeId.ToString(),
                        ImageName = productModel.ImageName,
                        ProductCost = productModel.ProductCost,
                        GST = productModel.GST,
                        TotalProductCost = productModel.TotalProductCost

                    });
                }
            }

            return productListModels;
        }

        public void DeleteProduct(Guid Id)
        {
            if (Id == Guid.Empty)
                throw new Exception("Product Id is not null or Empty");

            ProductModel? productModel
                = this._productRepository.Prodcuts.Where(X => X.Id == Id).FirstOrDefault();

            this._azureBlobService.DeleteImage(productModel.ImageName);

            if (productModel == null)
                throw new Exception("Product Model is not null or Empty");
            this._productRepository.Prodcuts.Remove(productModel);
            this._productRepository.SaveChanges();
        }

        public UpdateProductModel GetProductModelById(Guid Id)
        {
            if (Id == Guid.Empty)
                throw new Exception("Product Id is not null or empty");

            ProductModel? productModel
                = this._productRepository.Prodcuts.Where(e => e.Id == Id).FirstOrDefault();

            if (productModel == null)
                throw new Exception("Product Item is null or empty");

            UpdateProductModel updateProductModel = new UpdateProductModel()
            {
                Id = productModel.Id,
                ProductName = productModel.ProductName,
                ProductDescription = productModel.ProductDescription,
                BrandId = productModel.BrandId,
                TypeId = productModel.TypeId,
                ImageFilePath = productModel.ImagePath,
                ProductCost = productModel.ProductCost,
            };

            return updateProductModel;
        }

        public UpdateProductModel GetProductById(Guid id)
        {
            if (id == Guid.Empty)
                throw new Exception("Product Id is not null or empty");

            ProductModel? productModel
                = this._productRepository.Prodcuts.Where(e => e.Id == id).FirstOrDefault();

            if (productModel == null)
                throw new Exception("Product Item is null or empty");

            UpdateProductModel updateProductModel = new UpdateProductModel()
            {
                Id = productModel.Id,
                ProductName = productModel.ProductName,
                ProductDescription = productModel.ProductDescription,
                BrandId = productModel.BrandId,
                TypeId = productModel.TypeId,
                ImageFilePath = productModel.ImagePath,
                ProductCost = productModel.ProductCost,
            };

            return updateProductModel;
        }

        public async Task UpdateProduct(UpdateProductModel updateProductModel)
        {
            string newImageUrl = string.Empty;
            string newImageName = string.Empty;

            if (updateProductModel == null)
                throw new Exception("Product Updation is not null");

            ProductModel? productModel =
                this._productRepository.Prodcuts
                .Where(e => e.Id == updateProductModel.Id)
                .FirstOrDefault();

            if (productModel == null)
                throw new Exception("Product Model not found");


            // Update image only when user selects a new image
            if (updateProductModel.UploadImage != null)
            {
                // Upload new image to Azure Blob Storage
                (newImageUrl, newImageName) =
                    await this._azureBlobService.UploadImageAsync(
                        updateProductModel.UploadImage);

                // Delete old image from Azure Blob Storage
                if (!string.IsNullOrEmpty(productModel.ImageName))
                {
                    this._azureBlobService.DeleteImage(
                        productModel.ImageName);
                }

                // Store new image information
                productModel.ImageName = newImageName;
                productModel.ImagePath = newImageUrl;
            }


            // Update product details
            productModel.ProductName =
                updateProductModel.ProductName;

            productModel.ProductDescription =
                updateProductModel.ProductDescription;

            productModel.BrandId =
                updateProductModel.BrandId;

            productModel.TypeId =
                updateProductModel.TypeId;

            productModel.ProductCost =
                updateProductModel.ProductCost;

            productModel.TotalProductCost =
                CalculateGST(
                    productModel.ProductCost,
                    productModel.GST);


            // Update product in database
            this._productRepository.Prodcuts.Update(productModel);

            await this._productRepository.SaveChangesAsync();
        }

    }

   
    
}

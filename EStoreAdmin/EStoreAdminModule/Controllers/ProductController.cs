using EStoreModel.Models.BrandModels;
using EStoreModel.Models.Products;
using EStoreModel.Models.Types;
using EStoreModel.ServiceContracts;
using EStoreService;
using Microsoft.AspNetCore.Mvc;

namespace EStoreAdminModule.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IBrandService _brandService;
        private readonly ITypeService _typeService;

        public ProductController(IProductService productService,
            IBrandService brandService,
            ITypeService typeService)
        {
            _productService = productService;
            _brandService = brandService;
            _typeService = typeService;
        }

        [HttpGet]
        [Route("/")]
        public IActionResult Index()
        {
            List<ProductListModel>products=_productService.GetAllProducts();

            return View("ListProduct", products);
        }

        [HttpGet]
        [Route("CreateProduct")]
        public IActionResult CreateProduct()
        {
            List<BrandModel> brands = this._brandService.ListBrands();
            List<TypeModel> types = this._typeService.ListTypes();

            ViewBag.Brands = brands;
            ViewBag.Types = types;

            return View();
        }

        [HttpPost]
        [Route("CreateProduct")]
        public async Task< IActionResult> CreateProduct(CreateProductModel createProductModel)
        {
            if (!ModelState.IsValid)
            {
                List<BrandModel> brands = this._brandService.ListBrands();
                List<TypeModel> types = this._typeService.ListTypes();

                ViewBag.Brands = brands;
                ViewBag.Types = types;

                return View(createProductModel);
            }

            await _productService.CreateProductAsync(createProductModel);

            return RedirectToAction("Index");
        }
        [HttpGet]
        [Route ("DeleteProduct/{Id:guid}")]
        public ActionResult DeleteProduct(Guid Id)
        {
            this._productService.DeleteProduct(Id); 

            return RedirectToAction("Index");
        }
        [HttpGet]
        [Route("EditProduct/{Id:guid}")]
        public ActionResult EditProduct(Guid Id)
        {
            //We need to call a GetProductById Method

            List<BrandModel> brands = this._brandService.ListBrands();
            List<TypeModel> types = this._typeService.ListTypes();

            ViewBag.Brands = brands;
            ViewBag.Types = types;

            UpdateProductModel updateProductModel
                = this._productService.GetProductById(Id);

            return View(updateProductModel);
        }
        [HttpPost]
        [Route("EditProduct/{Id:guid}")]
        public async Task <IActionResult> EditProduct(UpdateProductModel updateProductModel,Guid Id)
        {
            //need to implement Updte the Product

            await this._productService.UpdateProduct(updateProductModel);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [Route("UpdateProduct/{Id:guid}")]
        public IActionResult UpdateProduct(UpdateProductModel updateProductModel,Guid Id)
        {
            return RedirectToAction("ListProduct");
        }
        
    }
}

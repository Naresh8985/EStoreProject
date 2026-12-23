using EStoreModel.Models.BrandModels;
using EStoreModel.ServiceContracts;
using EStoreService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EStoreAdminModule.Controllers
{
    public class BrandController : Controller
    {
        private readonly IBrandService _brandService;

        ///Dependency Injection of the IBrandService Object
       /// <param name="brandService"></ParamArrayAttribute>
        public BrandController(IBrandService brandService) 
        {
            _brandService=brandService;
        }

        [HttpGet]
        [Route("ListBrand")]
        public ActionResult Index() 
               
        {
           
            List<BrandModel> brandModels = 
              this._brandService.ListBrands();

            return View(brandModels);
        }
        [HttpGet]
        [Route("DeleteBrand/{Id:guid}")]
        public IActionResult DeleteBrand(Guid Id)
        {
            this._brandService.DeleteBrand(Id);

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("CreateBrand")]
        public IActionResult CreateBrand() 
        {

            return View();
        }


        [HttpPost]
        [Route("CreateBrand")]
        public  IActionResult CreateBrand(CreateBrandModel createBrandModel)
        {
            //Building  Logic to Insert Brand in the DB

            if(createBrandModel==null)
                throw new Exception("Brand Name is not null or Empty");

            //Call Brandservice to create a brand in the DB
            this._brandService.CreateBrand(createBrandModel);

            return RedirectToAction("Index");
        }
        [HttpGet]
        [Route("EditBrand/{Id:guid}")]
        public IActionResult EditBrand(Guid Id)
        {
            if(Id==Guid.Empty)
                throw new Exception("Brand Id is not null or Empty");

            UpdateBrandModel updateBrandModel
                =this._brandService.GetBrandById(Id);
            return View(updateBrandModel);
        }

        [HttpPost]
        [Route("UpdateBrand/{Id:guid}")]
        public IActionResult UpdateBrand(UpdateBrandModel updateBrandModel,Guid Id)
        {
            this._brandService.UpdateBrand(updateBrandModel);

            return RedirectToAction("Index");
        }

       
    }
}

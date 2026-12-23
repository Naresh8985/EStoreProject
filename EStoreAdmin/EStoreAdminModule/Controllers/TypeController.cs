using EStoreModel.Models.Types;
using EStoreModel.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EStoreAdminModule.Controllers
{
    public class TypeController : Controller
    {
        private readonly ITypeService _typeService;

        public TypeController(ITypeService typeService)
        {
            _typeService=typeService;
        }

        [HttpGet]
        [Route("ListType")]
        public IActionResult ListType()
        {

            List<TypeModel>typeModels=
                this._typeService.ListTypes();
            return View(typeModels);
        }

        [HttpGet]
        [Route("CreateType")]
        public IActionResult CreateType()
        {
            CreateTypeModel createTypeModel = new CreateTypeModel();
            return View(createTypeModel);
        }



        [HttpPost]
        [Route("CreateType")]
        public IActionResult CreateType(CreateTypeModel createTypeModel)
        {
            this._typeService.CreateType(createTypeModel);

            return RedirectToAction("ListType");
        }


        [HttpGet]
        [Route("DeleteType/{Id:guid}")]
        public IActionResult DeleteType(Guid Id)
        {
            this._typeService.DeleteType(Id);
            return RedirectToAction("ListType");
        }


        [HttpGet]
        [Route("EditType/{Id:guid}")]
        public IActionResult EditType(Guid Id)
        {

            UpdateTypeModel updateTypeModel =
                this._typeService.GetTypeById(Id);

            return View(updateTypeModel);

        }
        [HttpPost]
        [Route("Update Type/{id:guid}")]
        public IActionResult UpdateType(UpdateTypeModel updateTypeModel,Guid id)
        {
            this._typeService.UpdateType(updateTypeModel);
            return RedirectToAction("ListType");
        }
        
        
    }
}

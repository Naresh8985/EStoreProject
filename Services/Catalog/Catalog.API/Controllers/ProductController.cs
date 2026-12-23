using Catalog.Application.Queries;
using MediatR;
using Catalog.Application.Handlers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("GetAllProducts")]
        public IActionResult GetAllProduct()
        {
            var query = new GetAllProductQuery();
            var result = this._mediator.Send(query).Result;

            return Ok(result);
        }

        [HttpGet]
        [Route("GetProductByBrandID/{brandID:guid}")]
        public IActionResult GetProductByBrandID(Guid brandID)
        {
            var query = new GetProductByBrandIDQuery(brandID);
            var result = this._mediator.Send(query).Result;
            return Ok(result);
        }


        [HttpGet]
        [Route("GetProductByTypeID/{typeID:guid}")]
        public IActionResult GetProductByTypeID(Guid typeID)
        {
            var query = new GetProductByBrandIDQuery(typeID);
            var result = this._mediator.Send(query).Result;
            return Ok(result);
        }


    }
}

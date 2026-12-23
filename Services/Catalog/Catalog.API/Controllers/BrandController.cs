using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using Catalog.Application.Commands;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BrandController(IMediator mediator)
        {
            _mediator=mediator;
        }

        [HttpGet]
        [Route("GetAllBrands")]
        public IActionResult GetAllBrands()
        {
            var query=new GetAllBrandsQuery();

            var result=_mediator.Send(query).Result;

            return Ok(result);
        }
        [HttpPost]
        [Route("CreateBrand")]
        public async Task<IActionResult> CreateBrand(CreateBrandDTO createBrandDTO)
        {
            var command = new CreateBrandCommand(createBrandDTO);
            var result = await _mediator.Send(command);

            return Ok(true);
        } 
        [HttpDelete]
        [Route("DeleteBrand/{Id:guid}")]
        public async Task<IActionResult> DeleteBrand(Guid Id)
        {
            var command = new DeleteBrandCommand(Id);
            var result = await _mediator.Send(command);


            return Ok(result);
        }

        [HttpGet]
        [Route("GetBrandById/{Id:guid}")]
        public async Task <IActionResult> GetBrandbyId(Guid Id)
        {
            var query = new GetBrandbyIDQuery(Id);
            var result = _mediator.Send(query);
            return Ok(result);
        }

        [HttpPut]
        [Route("UpdateBrand")]
        public async Task<IActionResult> UpdateBrand(UpdateBrandDTO updateBrandDTO)
        {
            var command = new UpdateBrandCommand(updateBrandDTO);
            var result = _mediator.Send(command);
            return Ok(result);
        }
    }
}

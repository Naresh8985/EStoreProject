using Catalog.Application.Commands;
using Catalog.Application.Queries;
using Catalog.Core.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TypeController(IMediator mediator)
        {
            this._mediator = mediator;
        }

        [HttpGet]
        [Route("TypeList")]
        public async Task<IActionResult> ListType()
        {
            var query = new GetAllTypeQuery();

            List<TypeDTO> typeDTOs
                = await this._mediator.Send(query);

            return Ok(typeDTOs);
        }

        //Create,Update,Delete

        [HttpPost]
        [Route("CreateType")]
        public async Task<IActionResult> CreateType(String Name)
        {
            var command = new CreateTypeCommand(Name);
            var result = this._mediator.Send(command);

            return Ok();

        }
        [HttpDelete]
        [Route("DeleteTask")]
        public async Task<IActionResult> DeleteType(Guid Id)
        {
            var command = new DeleteTypeCommand(Id);

            var result = this._mediator.Send(command);

            return Ok();

        }
        [HttpGet]
        [Route("GetTypeById/{Id:guid}")]
        public async Task<IActionResult>GetTypeByIdQuery(Guid Id)
        {
            var query = new GetTypeByIDQuery(Id);
            var result = this._mediator.Send(query).Result;
            return Ok(result);
        }
        [HttpPut]
        [Route("UpdateType")]
        public async Task<IActionResult> UpdateType(UpdateTypeDTO updateTypeDTO)
        {
            var command = new UpdateTypeCommand(updateTypeDTO);
            var result = await this._mediator.Send(command);
            return Ok(result);
        }


       
    }

}
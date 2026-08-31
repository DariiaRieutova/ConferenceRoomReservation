using ConferenceRoomReservation.Domain.DTO.AddedServices;
using ConferenceRoomReservation.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceRoomReservation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddedServiceController : ControllerBase
    {
        private readonly IAddedServiceService _addedServiceService;

        public AddedServiceController(
            IAddedServiceService addedServiceService)
        {
            _addedServiceService = addedServiceService;
        }

        [HttpPost]
        public async Task<ActionResult<AddedServiceResponse>> CreateAddedService(
            CreateAddedServiceRequest request)
        {
            var response =
                await _addedServiceService.CreateAddedService(request);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPut]
        public async Task<ActionResult<AddedServiceResponse>> UpdateAddedService(
            UpdateAddedServiceRequest request)
        {
            var response =
                await _addedServiceService.UpdateAddedService(request);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete]
        public async Task<ActionResult<DeactivateAddedServiceResponse>> DeactivateAddedService(
            DeactivateAddedServiceRequest request)
        {
            var response =
                await _addedServiceService.DeactivateAddedService(request);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<List<AddedServiceResponse>>> GetAllAddedServices()
        {
            var response =
                await _addedServiceService.GetAllAddedServices();

            return Ok(response);
        }

        [HttpGet("by-ids")]
        public async Task<ActionResult<List<AddedServiceResponse>>> GetAddedServicesByIds(
            [FromQuery] List<long> ids)
        {
            var response =
                await _addedServiceService.GetAddedServicesByIds(ids);

            return Ok(response);
        }
    }
}
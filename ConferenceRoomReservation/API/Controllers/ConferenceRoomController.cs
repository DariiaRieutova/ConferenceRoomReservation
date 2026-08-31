using ConferenceRoomReservation.Domain.DTO.ConferenceRoom;
using ConferenceRoomReservation.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceRoomReservation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConferenceRoomController : ControllerBase
    {
        private readonly IConferenceRoomService _conferenceRoomService;

        public ConferenceRoomController(IConferenceRoomService conferenceRoomService)
        {
            _conferenceRoomService = conferenceRoomService;
        }

        [HttpPost]
        public async Task<ActionResult<CreateConferenceRoomResponse>> CreateConferenceRoom(CreateConferenceRoomRequest request)
        {
            var response =
                await _conferenceRoomService.CreateConferenceRoom(request);

            return StatusCode(StatusCodes.Status201Created, response);
        }

        [HttpPut]
        public async Task<ActionResult<UpdateConferenceRoomResponse>> UpdateConferenceRoom(UpdateConferenceRoomRequest request)
        {
            var response =
                await _conferenceRoomService.UpdateConferenceRoom(request);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpDelete]
        public async Task<ActionResult<DeactivateConferenceRoomResponse>> DeactivateConferenceRoom(DeactivateConferenceRoomRequest request)
        {
            var response =
                await _conferenceRoomService.DeactivateConferenceRoom(request);

            if (response == null)
            {
                return NotFound();
            }

            return Ok(response);
        }

        [HttpGet("available")]
        public async Task<ActionResult<SearchAvailableConferenceRoomsResponse>> SearchAvailableConferenceRooms([FromQuery] SearchAvailableConferenceRoomsRequest request)
        {
            var response =
                await _conferenceRoomService.SearchAvailableConferenceRooms(request);

            return Ok(response);
        }
    }
}

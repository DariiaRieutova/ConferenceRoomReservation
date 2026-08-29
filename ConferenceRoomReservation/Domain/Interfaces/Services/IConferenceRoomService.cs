using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.DTO.ConferenceRoom;

namespace ConferenceRoomReservation.Domain.Interfaces.Services
{
    public interface IConferenceRoomService
    {
        public Task<CreateConferenceRoomResponse> CreateConferenceRoom(CreateConferenceRoomRequest request);

        public Task<UpdateConferenceRoomResponse?> UpdateConferenceRoom(UpdateConferenceRoomRequest request);

        public Task<DeactivateConferenceRoomResponse?> DeactivateConferenceRoom(DeactivateConferenceRoomRequest request);

        public Task<SearchAvailableConferenceRoomsResponse> SearchAvailableConferenceRooms(SearchAvailableConferenceRoomsRequest request);

    }
}

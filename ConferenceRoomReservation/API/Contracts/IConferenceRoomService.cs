using ConferenceRoomReservation.RequestResponseModels.ConferenceRoom;

namespace ConferenceRoomReservation.API.Contracts
{
    public interface IConferenceRoomService
    {
        public Task<CreateConferenceRoomResponse> CreateConferenceRoom(CreateConferenceRoomRequest request);

        public Task<UpdateConferenceRoomResponse?> UpdateConferenceRoom(UpdateConferenceRoomRequest request);

        public Task<DeactivateConferenceRoomResponse?> DeactivateConferenceRoom(DeactivateConferenceRoomRequest request);

        public Task<SearchAvailableConferenceRoomsResponse> SearchAvailableConferenceRooms(SearchAvailableConferenceRoomsRequest request);

    }
}

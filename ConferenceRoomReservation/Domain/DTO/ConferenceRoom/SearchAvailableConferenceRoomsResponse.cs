namespace ConferenceRoomReservation.Domain.DTO.ConferenceRoom
{
    public class SearchAvailableConferenceRoomsResponse
    {
        public List<ConferenceRoomResponse> ConferenceRooms { get; set; } = new();
    }
}

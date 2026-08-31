namespace ConferenceRoomReservation.RequestResponseModels.ConferenceRoom
{
    public class SearchAvailableConferenceRoomsResponse
    {
        public List<ConferenceRoomResponse> ConferenceRooms { get; set; } = new();
    }
}

namespace ConferenceRoomReservation.RequestResponseModels.ConferenceRoom
{
    public class SearchAvailableConferenceRoomsRequest
    {
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int Capacity { get; set; }
    }
}

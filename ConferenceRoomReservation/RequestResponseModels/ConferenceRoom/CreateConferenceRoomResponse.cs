using ConferenceRoomReservation.RequestResponseModels.AddedServices;

namespace ConferenceRoomReservation.RequestResponseModels.ConferenceRoom
{
    public class CreateConferenceRoomResponse
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }

        public decimal PricePerHour { get; set; }

        public List<AddedServiceResponse> AddedServices { get; set; } = new();
    }
}

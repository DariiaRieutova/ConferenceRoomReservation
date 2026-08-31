using ConferenceRoomReservation.RequestResponseModels.AddedServices;

namespace ConferenceRoomReservation.RequestResponseModels.ConferenceRoom
{
    public class UpdateConferenceRoomRequest
    {
        public long ConferenceRoomId { get; set; }

        public required string Name { get; set; }

        public int Capacity { get; set; }

        public decimal PricePerHour { get; set; }

        public List<long> ExistingServiceIds { get; set; } = new();

        public List<CreateAddedServiceRequest> NewServices { get; set; } = new();
    }
}

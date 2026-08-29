using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.DTO.AddedServices;

namespace ConferenceRoomReservation.Domain.DTO.ConferenceRoom
{
    public class UpdateConferenceRoomRequest
    {
        public long ConferenceRoomId { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }

        public decimal PricePerHour { get; set; }

        public List<long> ExistingServiceIds { get; set; } = new();

        public List<CreateAddedServiceRequest> NewServices { get; set; } = new();
    }
}

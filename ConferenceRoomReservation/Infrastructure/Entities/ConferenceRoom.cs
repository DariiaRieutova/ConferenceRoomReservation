namespace ConferenceRoomReservation.Infrastructure.Entities
{
    public class ConferenceRoom
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public int Capacity { get; set; }

        public decimal PricePerHour { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public List<AddedService> AddedServices { get; set; } = new();
    }

}

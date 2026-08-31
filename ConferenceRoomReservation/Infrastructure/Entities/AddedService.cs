namespace ConferenceRoomReservation.Infrastructure.Entities
{
    public class AddedService
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public decimal Price { get; set; }

        public List<ConferenceRoom> ConferenceRooms { get; set; } = new();

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

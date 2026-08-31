namespace ConferenceRoomReservation.Domain.OrderDomain.Entities
{
    public class AddedServiceDomainEntity
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

namespace ConferenceRoomReservation.Domain.OrderDomain.Entities
{
    public class OrderDomainEntity
    {
        public long Id { get; set; }

        public long ConferenceRoomId { get; set; }

        public long CustomerId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public List<OrderServiceDomainEntity> OrderServices { get; set; } = new();

        public OrderStatus Status { get; set; }

        public OrderReceiptDomainEntity? Receipt { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public enum OrderStatus
        {
            Reserved,
            InProgress,
            Cancelled,
            Completed
        }
    }
}

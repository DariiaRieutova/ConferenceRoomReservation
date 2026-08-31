namespace ConferenceRoomReservation.Domain.OrderDomain.Entities
{
    public class OrderReceiptDomainEntity
    {
        public long OrderId { get; set; }

        public required string UserName { get; set; }

        public required string UserPhoneNumber { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

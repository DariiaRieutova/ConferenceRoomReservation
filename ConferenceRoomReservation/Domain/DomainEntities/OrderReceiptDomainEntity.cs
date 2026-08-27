namespace ConferenceRoomReservation.Domain.DomainEntities
{
    public class OrderReceiptDomainEntity
    {
        public long OrderId { get; set; }

        public string UserName { get; set; }

        public string UserPhoneNumber { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

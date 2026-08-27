namespace ConferenceRoomReservation.Domain.DomainEntities
{
    public class OrderServiceDomainEntity
    {
        public long OrderId { get; set; }

        public long AddedServiceId { get; set; }

        public decimal PriceAtBooking { get; set; }

        public string NameAtBooking { get; set; }
    }
}

namespace ConferenceRoomReservation.Infrastructure.Entities
{
    public class OrderService
    {
        public long OrderId { get; set; }

        public Order? Order { get; set; }

        public long AddedServiceId { get; set; }

        public decimal PriceAtBooking { get; set; }

        public required string  NameAtBooking { get; set; }
    }
}

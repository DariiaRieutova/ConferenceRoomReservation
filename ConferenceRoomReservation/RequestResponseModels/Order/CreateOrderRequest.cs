namespace ConferenceRoomReservation.RequestResponseModels.Order
{
    public class CreateOrderRequest
    {
        public long ConferenceRoomId { get; set; }

        public long CustomerId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public List<long> AddedServiceIds { get; set; } = new();
    }
}

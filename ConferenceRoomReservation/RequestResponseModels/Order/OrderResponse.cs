namespace ConferenceRoomReservation.RequestResponseModels.Order
{
    public class OrderResponse
    {
        public long Id { get; set; }

        public long ConferenceRoomId { get; set; }

        public long CustomerId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public List<long> AddedServiceIds { get; set; } = new();

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}

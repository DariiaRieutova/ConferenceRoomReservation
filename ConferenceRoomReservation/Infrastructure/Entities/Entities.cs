namespace ConferenceRoomReservation.Infrastructure.Entities
{
    public class ConferenceRoom
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }

        public decimal PricePerHour { get; set; }

        public List<AddedService> AddedServices { get; set; }
    }

    public class AddedService
    {
        public long AddedServiceId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public List<ConferenceRoom> ConferenceRooms { get; set; }

        public List<OrderService> OrderServices { get; set; } = new();
    }

    public class Order
    {
        public long Id { get; set; }

        public long ConferenceRoomId { get; set; }

        public User Customer { get; set; }

        public long CustomerId { get; set; }

        public ConferenceRoom ConferenceRoom { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public List<OrderService> OrderServices { get; set; }

        public bool IsActive { get; set; }

        public OrderStatus Status { get; set; }

        public decimal TotalPrice { get; set; }

        public enum OrderStatus
        {
            Reserved,
            InProgress,
            Cancelled,
            Completed
        }
    }

    public class OrderService
    {
        public long Id { get; set; }

        public long OrderId { get; set; }

        public Order Order { get; set; }

        public long AddedServiceId { get; set; }

        public AddedService AddedService { get; set; }

        public decimal PriceAtBooking { get; set; }
    }

    public class User
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string PhoneNumber { get; set; }

        public UserRole Role { get; set; }

        public List<Order> Orders { get; set; } 

        public enum UserRole
        {
            Admin,
            Customer,
            Owner
        }
    }
}

namespace ConferenceRoomReservation.Domain.UserDomain.Entities
{
    public class UserDomainEntity
    {
        public long Id { get; set; }

        public required string Name { get; set; }

        public required string PhoneNumber { get; set; }

        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public enum UserRole
        {
            Admin,
            Customer,
            Owner
        }
    }
}

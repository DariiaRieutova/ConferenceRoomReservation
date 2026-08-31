namespace ConferenceRoomReservation.Domain.Services
{
    public class RentalRate
    {
        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public decimal Multiplier { get; set; }
    }
}

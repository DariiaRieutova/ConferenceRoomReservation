using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.ValueObjects;

namespace ConferenceRoomReservation.Domain.OrderDomain.Services
{
    public class RentalPriceCalculator : IRentalPriceCalculator
    {
        private readonly List<RentalRate> _rentalRates =
        [
            new RentalRate
            {
                StartTime = new TimeSpan(6, 0, 0),
                EndTime = new TimeSpan(9, 0, 0),
                Multiplier = 0.90m
            },

            new RentalRate
            {
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(12, 0, 0),
                Multiplier = 1.00m
            },

            new RentalRate
            {
                StartTime = new TimeSpan(12, 0, 0),
                EndTime = new TimeSpan(14, 0, 0),
                Multiplier = 1.15m
            },

            new RentalRate
            {
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(18, 0, 0),
                Multiplier = 1.00m
            },

            new RentalRate
            {
                StartTime = new TimeSpan(18, 0, 0),
                EndTime = new TimeSpan(23, 0, 0),
                Multiplier = 0.80m
            }
        ];

        public decimal CalculateRentalPrice(decimal pricePerHour, DateTime startTime, DateTime endTime)
        {
            if (pricePerHour < 0)
            {
                throw new ArgumentException("Price per hour cannot be negative.");  //todo: add error handling 
            }

            if (startTime >= endTime)
            {
                throw new ArgumentException("Start time must be earlier than end time.");
            }

            if (startTime < DateTime.UtcNow)
            {
                throw new ArgumentException("Start time can not be earlier than today");
            }

            if (startTime.TimeOfDay < new TimeSpan(6, 0, 0)) //if the booking starts before 6:00 AM, throw an exception
            {
                throw new ArgumentException("Booking cannot start before 06:00.");
            }

            if (endTime.Date != startTime.Date 
                || endTime.TimeOfDay > new TimeSpan(23, 0, 0))
            {
                throw new ArgumentException(
                    "Booking must start and end on the same day and cannot end after 23:00.");
            }

            if (endTime - startTime < TimeSpan.FromHours(1))
            {
                throw new ArgumentException("Minimum booking duration is 1 hour.");
            }

            if (startTime.Minute != 0 || startTime.Second != 0 
                || endTime.Minute != 0 || endTime.Second != 0)
            {
                throw new ArgumentException("Booking must start and end at a full hour.");
            }

            decimal totalPrice = 0;

            DateTime currentTime = startTime;

            while (currentTime < endTime)
            {
                var rate = _rentalRates.FirstOrDefault(
                        r =>
                            r.StartTime <= currentTime.TimeOfDay 
                            && currentTime.TimeOfDay < r.EndTime);

                if (rate == null)
                {
                    throw new InvalidOperationException("No rental rate found for the given time."); //todo: add error handling
                }

                totalPrice += pricePerHour * rate.Multiplier;

                currentTime = currentTime.AddHours(1);
            }

            return totalPrice;

        }
    }
}

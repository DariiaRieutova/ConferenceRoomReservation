using ConferenceRoomReservation.Domain.Services;

namespace ConferenceRoomReservation.Domain.Interfaces.Services.Calculators
{
    public interface IRentalPriceCalculator
    {
        decimal CalculateRentalPrice(
            decimal pricePerHour, 
            DateTime startTime, 
            DateTime endTime);

    }
}

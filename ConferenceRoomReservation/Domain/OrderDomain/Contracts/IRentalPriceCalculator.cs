using ConferenceRoomReservation.Domain.Services;

namespace ConferenceRoomReservation.Domain.OrderDomain.Contracts
{
    public interface IRentalPriceCalculator
    {
        decimal CalculateRentalPrice(
            decimal pricePerHour, 
            DateTime startTime, 
            DateTime endTime);

    }
}

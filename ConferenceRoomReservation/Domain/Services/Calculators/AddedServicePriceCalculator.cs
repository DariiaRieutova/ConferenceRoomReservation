using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.Interfaces.Services.Calculators;

namespace ConferenceRoomReservation.Domain.Services.Calculators
{
    public class AddedServicePriceCalculator : IAddedServicePriceCalculator
    {
        public decimal CalculateAddedServicesPrice(IEnumerable<AddedServiceDomainEntity> addedServices)
        {
            return addedServices.Sum(service => service.Price);
        }
    }
}

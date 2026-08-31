using ConferenceRoomReservation.Domain.DomainEntities;

namespace ConferenceRoomReservation.Domain.Interfaces.Services.Calculators
{
    public interface IAddedServicePriceCalculator
    {
        decimal CalculateAddedServicesPrice(IEnumerable<AddedServiceDomainEntity> addedServices);
    }
}

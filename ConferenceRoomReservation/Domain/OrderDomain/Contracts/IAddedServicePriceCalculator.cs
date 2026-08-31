using ConferenceRoomReservation.Domain.OrderDomain.Entities;

namespace ConferenceRoomReservation.Domain.OrderDomain.Contracts
{
    public interface IAddedServicePriceCalculator
    {
        decimal CalculateAddedServicesPrice(IEnumerable<AddedServiceDomainEntity> addedServices);
    }
}

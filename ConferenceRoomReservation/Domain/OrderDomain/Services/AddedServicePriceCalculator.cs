using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;

namespace ConferenceRoomReservation.Domain.OrderDomain.Services
{
    public class AddedServicePriceCalculator : IAddedServicePriceCalculator
    {
        public decimal CalculateAddedServicesPrice(IEnumerable<AddedServiceDomainEntity> addedServices)
        {
            return addedServices.Sum(service => service.Price);
        }
    }
}

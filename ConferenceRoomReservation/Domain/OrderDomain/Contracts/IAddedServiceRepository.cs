using ConferenceRoomReservation.Domain.OrderDomain.Entities;

namespace ConferenceRoomReservation.Domain.OrderDomain.Contracts
{
    public interface IAddedServiceRepository
    {
        public Task<AddedServiceDomainEntity?> GetAddedServiceById(long id);

        public Task<List<AddedServiceDomainEntity>> GetAddedServicesByIds(List<long> ids);

        public Task<List<AddedServiceDomainEntity>> GetAllAddedServices();

        public Task<AddedServiceDomainEntity> CreateAddedService(AddedServiceDomainEntity addedService);

        public Task<AddedServiceDomainEntity?> UpdateAddedService(long id, AddedServiceDomainEntity updatedAddedService);

        public Task<AddedServiceDomainEntity?> DeactivateAddedService(long id);
    }
}

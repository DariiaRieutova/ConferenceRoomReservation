using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class AddedServiceMapper
    {
        public static AddedServiceDomainEntity MapToDomainEntity(AddedService addedServiceEntity)
        {
            return new AddedServiceDomainEntity
            {
                Id = addedServiceEntity.Id,
                Name = addedServiceEntity.Name,
                Price = addedServiceEntity.Price,
                IsActive = addedServiceEntity.IsActive,
                CreatedAt = addedServiceEntity.CreatedAt,
                UpdatedAt = addedServiceEntity.UpdatedAt
            };
        }
        public static AddedService MapToEntity(AddedServiceDomainEntity addedServiceDomainEntity)
        {
            return new AddedService
            {
                Id = addedServiceDomainEntity.Id,
                Name = addedServiceDomainEntity.Name,
                Price = addedServiceDomainEntity.Price,
                IsActive = addedServiceDomainEntity.IsActive,
                CreatedAt = addedServiceDomainEntity.CreatedAt,
                UpdatedAt = addedServiceDomainEntity.UpdatedAt
            };
        }
    }
}

using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Entities;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class ConferenceRoomMapper
    {
        public static ConferenceRoomDomainEntity MapToDomainEntity(ConferenceRoom conferenceRoomEntity)
        {
            return new ConferenceRoomDomainEntity
            {
                Id = conferenceRoomEntity.Id,
                Name = conferenceRoomEntity.Name,
                Capacity = conferenceRoomEntity.Capacity,
                PricePerHour = conferenceRoomEntity.PricePerHour,
                IsActive = conferenceRoomEntity.IsActive,
                CreatedAt = conferenceRoomEntity.CreatedAt,
                UpdatedAt = conferenceRoomEntity.UpdatedAt,
                AddedServices = conferenceRoomEntity.AddedServices?
                    .Select(AddedServiceMapper.MapToDomainEntity)
                    .ToList() ?? new List<AddedServiceDomainEntity>()

            };
        }
        public static ConferenceRoom MapToEntity(ConferenceRoomDomainEntity conferenceRoomDomainEntity)
        {
            return new ConferenceRoom
            {
                Id = conferenceRoomDomainEntity.Id,
                Name = conferenceRoomDomainEntity.Name,
                Capacity = conferenceRoomDomainEntity.Capacity,
                PricePerHour = conferenceRoomDomainEntity.PricePerHour,
                IsActive = conferenceRoomDomainEntity.IsActive,
                CreatedAt = conferenceRoomDomainEntity.CreatedAt,
                UpdatedAt = conferenceRoomDomainEntity.UpdatedAt,
                AddedServices = conferenceRoomDomainEntity.AddedServices?
                    .Select(AddedServiceMapper.MapToEntity)
                    .ToList() ?? new List<AddedService>(),
            };
        }
    }
}

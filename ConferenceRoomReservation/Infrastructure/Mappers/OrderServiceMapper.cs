using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class OrderServiceMapper
    {
        public static OrderServiceDomainEntity MapToDomainEntity(OrderService orderServiceEntity)
        {
            return new OrderServiceDomainEntity
            {
                OrderId = orderServiceEntity.OrderId,
                AddedServiceId = orderServiceEntity.AddedServiceId,
                PriceAtBooking = orderServiceEntity.PriceAtBooking,
                NameAtBooking = orderServiceEntity.NameAtBooking
            };
        }

        public static OrderService MapToEntity(OrderServiceDomainEntity orderServiceDomainEntity)
        {
            return new OrderService
            {
                OrderId = orderServiceDomainEntity.OrderId,
                AddedServiceId = orderServiceDomainEntity.AddedServiceId,
                PriceAtBooking = orderServiceDomainEntity.PriceAtBooking,
                NameAtBooking = orderServiceDomainEntity.NameAtBooking
            };
        }
    }
}

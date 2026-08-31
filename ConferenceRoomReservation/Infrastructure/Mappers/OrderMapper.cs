using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class OrderMapper
    {
        public static OrderDomainEntity MapToDomainEntity(Order orderEntity)
        {
            return new OrderDomainEntity
            {
                Id = orderEntity.Id,
                ConferenceRoomId = orderEntity.ConferenceRoomId,
                CustomerId = orderEntity.CustomerId,
                StartTime = orderEntity.StartTime,
                EndTime = orderEntity.EndTime,
                OrderServices = orderEntity.OrderServices?
                    .Select(OrderServiceMapper.MapToDomainEntity)
                    .ToList() ?? new(),
                Status = (OrderDomainEntity.OrderStatus)orderEntity.Status,
                Receipt = orderEntity.Receipt != null
                    ? OrderReceiptMapper.MapToDomainEntity(orderEntity.Receipt)
                    : null,
                CreatedAt = orderEntity.CreatedAt,
                UpdatedAt = orderEntity.UpdatedAt
            };
        }

        public static Order MapToEntity(OrderDomainEntity orderDomainEntity)
        {
            return new Order
            {
                Id = orderDomainEntity.Id,
                ConferenceRoomId = orderDomainEntity.ConferenceRoomId,
                CustomerId = orderDomainEntity.CustomerId,
                StartTime = orderDomainEntity.StartTime,
                EndTime = orderDomainEntity.EndTime,
                OrderServices = orderDomainEntity.OrderServices?
                    .Select(OrderServiceMapper.MapToEntity)
                    .ToList() ?? new(),
                Status = (Order.OrderStatus)orderDomainEntity.Status,
                Receipt = orderDomainEntity.Receipt != null
                    ? OrderReceiptMapper.MapToEntity(orderDomainEntity.Receipt)
                    : null,
                CreatedAt = orderDomainEntity.CreatedAt,
                UpdatedAt = orderDomainEntity.UpdatedAt
            };
        }
    }
}

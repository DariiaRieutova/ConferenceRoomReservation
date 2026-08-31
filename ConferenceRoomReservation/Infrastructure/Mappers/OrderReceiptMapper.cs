using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Entities;

namespace ConferenceRoomReservation.Infrastructure.Mappers
{
    public static class OrderReceiptMapper
    {
        public static OrderReceiptDomainEntity MapToDomainEntity(OrderReceipt orderReceiptEntity)
        {
            return new OrderReceiptDomainEntity
            {
                OrderId = orderReceiptEntity.OrderId,
                UserName = orderReceiptEntity.UserName,
                UserPhoneNumber = orderReceiptEntity.UserPhoneNumber,
                TotalAmount = orderReceiptEntity.TotalAmount,
                CreatedAt = orderReceiptEntity.CreatedAt,
                UpdatedAt = orderReceiptEntity.UpdatedAt
            };
        }

        public static OrderReceipt MapToEntity(OrderReceiptDomainEntity orderReceiptDomainEntity)
        {
            return new OrderReceipt
            {
                OrderId = orderReceiptDomainEntity.OrderId,
                UserName = orderReceiptDomainEntity.UserName,
                UserPhoneNumber = orderReceiptDomainEntity.UserPhoneNumber,
                TotalAmount = orderReceiptDomainEntity.TotalAmount,
                CreatedAt = orderReceiptDomainEntity.CreatedAt,
                UpdatedAt = orderReceiptDomainEntity.UpdatedAt
            };
        }
    }
}
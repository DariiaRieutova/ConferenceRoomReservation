using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Infrastructure.Data;
using ConferenceRoomReservation.Infrastructure.Entities;
using ConferenceRoomReservation.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using static ConferenceRoomReservation.Domain.OrderDomain.Entities.OrderDomainEntity;

namespace ConferenceRoomReservation.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrderDomainEntity?> CancelOrder(long id)
        {
            var orderEntity = await _context.Orders.FindAsync(id);

            if (orderEntity == null)
            {
                return null; // TODO: add error handling
            }

            orderEntity.Status = Infrastructure.Entities.Order.OrderStatus.Cancelled;

            await _context.SaveChangesAsync();

            return OrderMapper.MapToDomainEntity(orderEntity);
        }

        public async Task<OrderDomainEntity> CreateOrder(OrderDomainEntity order)
        {
            var newOrderEntity = OrderMapper.MapToEntity(order);

            var createdOrderEntity = await _context.Orders.AddAsync(newOrderEntity);

            await _context.SaveChangesAsync();

            return OrderMapper.MapToDomainEntity(createdOrderEntity.Entity);
        }

        public async Task<OrderDomainEntity?> GetOrderById(long id)
        {
            var orderEntity = await _context.Orders.FindAsync(id);

            if (orderEntity == null)
            {
                return null; //todo: add error handling
            }

            var orderDomainEntity = OrderMapper.MapToDomainEntity(orderEntity);

            return orderDomainEntity;
        }
        public async Task<IEnumerable<OrderDomainEntity>> GetAllOrders()
        {
            var orders = await _context.Orders.ToListAsync();

            return orders.Select(OrderMapper.MapToDomainEntity);
        }

        public async Task<bool> HasOverlappingOrder(long conferenceRoomId, DateTime startTime, DateTime endTime)
        {
            return await _context.Orders.AnyAsync(order =>
                order.ConferenceRoomId == conferenceRoomId &&
                order.Status == Order.OrderStatus.Reserved &&
                order.StartTime < endTime &&
                order.EndTime > startTime);
        }
    }
}

using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.Interfaces.Repositories;
using ConferenceRoomReservation.Infrastructure.Data;
using ConferenceRoomReservation.Infrastructure.Mappers;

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
    }
}

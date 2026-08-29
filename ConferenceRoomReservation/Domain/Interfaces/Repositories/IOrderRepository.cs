using ConferenceRoomReservation.Domain.DomainEntities;

namespace ConferenceRoomReservation.Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        public Task<OrderDomainEntity> CreateOrder(OrderDomainEntity order);

        public Task<OrderDomainEntity?> GetOrderById(long id);

        public Task<OrderDomainEntity?> CancelOrder(long id);
    }
}

using ConferenceRoomReservation.Domain.DomainEntities;

namespace ConferenceRoomReservation.Domain.Interfaces.Repositories
{
    public interface IOrderRepository
    {
        public Task<OrderDomainEntity> CreateOrder(OrderDomainEntity order);

        public Task<OrderDomainEntity?> GetOrderById(long id);

        public Task<OrderDomainEntity?> CancelOrder(long id);

        public Task<IEnumerable<OrderDomainEntity>> GetAllOrders();

        Task<bool> HasOverlappingOrder(
                long conferenceRoomId,
                DateTime startTime,
                DateTime endTime);
    }
}

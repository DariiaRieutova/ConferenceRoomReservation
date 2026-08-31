using ConferenceRoomReservation.Domain.OrderDomain.Entities;

namespace ConferenceRoomReservation.Domain.OrderDomain.Contracts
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

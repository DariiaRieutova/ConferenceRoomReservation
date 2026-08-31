using ConferenceRoomReservation.Domain.DTO.Order;

namespace ConferenceRoomReservation.Domain.Interfaces.Services
{
    public interface IOrderService 
    {
        Task<OrderResponse> CreateOrder(CreateOrderRequest request);

        Task<OrderResponse?> GetOrderById(long id);

        Task<IEnumerable<OrderResponse>> GetAllOrders();

        Task CancelOrder(long id);
    }
}

using ConferenceRoomReservation.RequestResponseModels.Order;

namespace ConferenceRoomReservation.API.Contracts
{
    public interface IOrderService 
    {
        Task<OrderResponse> CreateOrder(CreateOrderRequest request);

        Task<OrderResponse?> GetOrderById(long id);

        Task<IEnumerable<OrderResponse>> GetAllOrders();

        Task CancelOrder(long id);
    }
}

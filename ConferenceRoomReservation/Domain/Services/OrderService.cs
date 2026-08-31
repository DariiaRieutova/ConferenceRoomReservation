using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.DTO.Order;
using ConferenceRoomReservation.Domain.Interfaces.Repositories;
using ConferenceRoomReservation.Domain.Interfaces.Services;

namespace ConferenceRoomReservation.Domain.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task CancelOrder(long id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
            {
                return;
            }

            await _orderRepository.CancelOrder(id);
        }

        public async Task<OrderResponse> CreateOrder(CreateOrderRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<OrderResponse>> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();

            return orders.Select(order => new OrderResponse
            {
                Id = order.Id,
                ConferenceRoomId = order.ConferenceRoomId,
                CustomerId = order.CustomerId,
                StartTime = order.StartTime,
                EndTime = order.EndTime,
                AddedServiceIds = order.OrderServices
                    .Select(x => x.AddedServiceId)
                    .ToList(),
                TotalPrice = order.Receipt?.TotalAmount ?? 0,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt
            });
        }

        public async Task<OrderResponse?> GetOrderById(long id)
        {
            var order = await _orderRepository.GetOrderById(id);

            if (order == null)
            {
                return null; //todo: add error handler
            }

            return new OrderResponse
            {
                Id = order.Id,
                ConferenceRoomId = order.ConferenceRoomId,
                CustomerId = order.CustomerId,
                StartTime = order.StartTime,
                EndTime = order.EndTime,
                AddedServiceIds = order.OrderServices
                    .Select(x => x.AddedServiceId)
                    .ToList(),
                TotalPrice = order.Receipt?.TotalAmount ?? 0,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt
            };

        }
    }
}

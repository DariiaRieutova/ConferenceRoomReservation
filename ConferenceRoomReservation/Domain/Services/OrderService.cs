using ConferenceRoomReservation.Domain.Interfaces.Repositories;
using ConferenceRoomReservation.Domain.Interfaces.Services;

namespace ConferenceRoomReservation.Domain.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderService _orderService;

        public OrderService(IOrderService orderService)
        {
            _orderService = orderService;
        }


    }
}

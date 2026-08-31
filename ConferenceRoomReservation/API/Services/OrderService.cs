using ConferenceRoomReservation.API.Contracts;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Contracts;
using ConferenceRoomReservation.Domain.DomainEntities;
using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Domain.UserDomain.Contracts;
using ConferenceRoomReservation.RequestResponseModels.Order;

namespace ConferenceRoomReservation.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IConferenceRoomRepository _conferenceRoomRepository;
        private readonly IAddedServiceRepository _addedServiceRepository;
        private readonly IUserRepository _userRepository;
        private readonly IRentalPriceCalculator _rentalPriceCalculator;
        private readonly IAddedServicePriceCalculator _addedServicePriceCalculator;

        public OrderService(
            IOrderRepository orderRepository,
            IConferenceRoomRepository conferenceRoomRepository,
            IAddedServiceRepository addedServiceRepository,
            IUserRepository userRepository,
            IRentalPriceCalculator rentalPriceCalculator,
            IAddedServicePriceCalculator addedServicePriceCalculator
            )
        {
            _orderRepository = orderRepository;
            _conferenceRoomRepository = conferenceRoomRepository;
            _addedServiceRepository = addedServiceRepository;
            _userRepository = userRepository;
            _rentalPriceCalculator = rentalPriceCalculator;
            _addedServicePriceCalculator = addedServicePriceCalculator;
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
            var conferenceRoom =
                await _conferenceRoomRepository.GetById(request.ConferenceRoomId);

            if (conferenceRoom == null)
            {
                throw new ArgumentException(
                    "Conference room not found."); // TODO: add error handler
            }

            if (!conferenceRoom.IsActive)
            {
                throw new InvalidOperationException(
                    "Conference room is inactive."); // TODO: add error handler
            }

            var customer =
                await _userRepository.GetById(request.CustomerId);

            if (customer == null)
            {
                throw new ArgumentException(
                    "Customer not found."); // TODO: add error handler
            }

            var hasOverlappingOrder =
                await _orderRepository.HasOverlappingOrder(
                    request.ConferenceRoomId,
                    request.StartTime,
                    request.EndTime);

            if (hasOverlappingOrder)
            {
                throw new InvalidOperationException(
                    "The conference room is already reserved for the selected time."); // TODO: add error handler
            }

            var addedServices =
                await _addedServiceRepository.GetAddedServicesByIds(
                    request.AddedServiceIds);

            if (addedServices.Count != request.AddedServiceIds.Count)
            {
                throw new ArgumentException(
                    "One or more added services were not found."); // TODO: add error handler
            }

            if (addedServices.Any(service => !service.IsActive))
            {
                throw new InvalidOperationException(
                    "One or more added services are inactive."); // TODO: add error handler
            }

            var roomPrice =
                _rentalPriceCalculator.CalculateRentalPrice(
                    conferenceRoom.PricePerHour,
                    request.StartTime,
                    request.EndTime);

            var addedServicesPrice =
                _addedServicePriceCalculator.CalculateAddedServicesPrice(
                    addedServices);

            var totalPrice = roomPrice + addedServicesPrice;

            var now = DateTime.UtcNow;

            var order = new OrderDomainEntity
            {
                ConferenceRoomId = request.ConferenceRoomId,
                CustomerId = request.CustomerId,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                Status = OrderDomainEntity.OrderStatus.Reserved,
                OrderServices = addedServices
                    .Select(service => new OrderServiceDomainEntity
                    {
                        AddedServiceId = service.Id,
                        PriceAtBooking = service.Price,
                        NameAtBooking = service.Name
                    })
                    .ToList(),
                Receipt = new OrderReceiptDomainEntity
                {
                    UserName = customer.Name,
                    UserPhoneNumber = customer.PhoneNumber,
                    TotalAmount = totalPrice,
                    CreatedAt = now
                },

                CreatedAt = now
            };

            var createdOrder =
                await _orderRepository.CreateOrder(order);

            return new OrderResponse
            {
                Id = createdOrder.Id,
                ConferenceRoomId = createdOrder.ConferenceRoomId,
                CustomerId = createdOrder.CustomerId,
                StartTime = createdOrder.StartTime,
                EndTime = createdOrder.EndTime,
                AddedServiceIds = createdOrder.OrderServices
                    .Select(x => x.AddedServiceId)
                    .ToList(),
                TotalPrice = createdOrder.Receipt?.TotalAmount ?? 0,
                Status = createdOrder.Status.ToString(),
                CreatedAt = createdOrder.CreatedAt,
                UpdatedAt = createdOrder.UpdatedAt
            };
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

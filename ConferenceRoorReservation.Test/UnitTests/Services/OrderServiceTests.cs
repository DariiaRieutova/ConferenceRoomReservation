using ConferenceRoomReservation.API.Services;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Contracts;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Entities;
using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Domain.UserDomain.Contracts;
using ConferenceRoomReservation.Domain.UserDomain.Entities;
using ConferenceRoomReservation.RequestResponseModels.Order;
using Moq;

namespace ConferenceRoomReservation.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _orderRepositoryMock;
        private readonly Mock<IConferenceRoomRepository> _conferenceRoomRepositoryMock;
        private readonly Mock<IAddedServiceRepository> _addedServiceRepositoryMock;
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IRentalPriceCalculator> _rentalPriceCalculatorMock;
        private readonly Mock<IAddedServicePriceCalculator> _addedServicePriceCalculatorMock;

        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _orderRepositoryMock = new Mock<IOrderRepository>();
            _conferenceRoomRepositoryMock = new Mock<IConferenceRoomRepository>();
            _addedServiceRepositoryMock = new Mock<IAddedServiceRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _rentalPriceCalculatorMock = new Mock<IRentalPriceCalculator>();
            _addedServicePriceCalculatorMock = new Mock<IAddedServicePriceCalculator>();

            _service = new OrderService(
                _orderRepositoryMock.Object,
                _conferenceRoomRepositoryMock.Object,
                _addedServiceRepositoryMock.Object,
                _userRepositoryMock.Object,
                _rentalPriceCalculatorMock.Object,
                _addedServicePriceCalculatorMock.Object);
        }

        private static CreateOrderRequest CreateTestCreateOrderRequest()
        {
            return new CreateOrderRequest
            {
                ConferenceRoomId = 1,
                CustomerId = 1,
                StartTime = new DateTime(2026, 9, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 9, 1, 12, 0, 0),
                AddedServiceIds = new List<long> { 1, 2 }
            };
        }

        private static ConferenceRoomDomainEntity CreateTestConferenceRoom()
        {
            return new ConferenceRoomDomainEntity
            {
                Id = 1,
                Name = "Conference Room A",
                Capacity = 50,
                PricePerHour = 2000,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static UserDomainEntity CreateTestCustomer()
        {
            return new UserDomainEntity
            {
                Id = 1,
                Name = "Test Customer",
                PhoneNumber = "+380000000000",
                Role = UserDomainEntity.UserRole.Customer,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static OrderDomainEntity CreateTestOrder(long id = 1)
        {
            var now = DateTime.UtcNow;

            return new OrderDomainEntity
            {
                Id = id,
                ConferenceRoomId = 1,
                CustomerId = 1,
                StartTime = new DateTime(2026, 9, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 9, 1, 12, 0, 0),

                Status = OrderDomainEntity.OrderStatus.Reserved,

                OrderServices = new List<OrderServiceDomainEntity>
        {
            new OrderServiceDomainEntity
            {
                AddedServiceId = 1,
                NameAtBooking = "Projector",
                PriceAtBooking = 500
            },
            new OrderServiceDomainEntity
            {
                AddedServiceId = 2,
                NameAtBooking = "Wi-Fi",
                PriceAtBooking = 300
            }
        },

                Receipt = new OrderReceiptDomainEntity
                {
                    OrderId = id,
                    UserName = "Test Customer",
                    UserPhoneNumber = "+380000000000",
                    TotalAmount = 4800,
                    CreatedAt = now
                },

                CreatedAt = now
            };
        }



        [Fact]
        public async Task CreateOrder_ValidRequest_ReturnsOrderResponse()
        {
            // Arrange
            var request = new CreateOrderRequest
            {
                ConferenceRoomId = 1,
                CustomerId = 1,
                StartTime = new DateTime(2026, 9, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 9, 1, 12, 0, 0),
                AddedServiceIds = new List<long> { 1, 2 }
            };

            var room = CreateTestConferenceRoom();
            var customer = CreateTestCustomer();

            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new AddedServiceDomainEntity
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            var createdOrder = CreateTestOrder();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            _userRepositoryMock
                .Setup(x => x.GetById(request.CustomerId))
                .ReturnsAsync(customer);

            _orderRepositoryMock
                .Setup(x => x.HasOverlappingOrder(
                    request.ConferenceRoomId,
                    request.StartTime,
                    request.EndTime))
                .ReturnsAsync(false);

            _addedServiceRepositoryMock
                .Setup(x => x.GetAddedServicesByIds(request.AddedServiceIds))
                .ReturnsAsync(services);

            _rentalPriceCalculatorMock
                .Setup(x => x.CalculateRentalPrice(
                    room.PricePerHour,
                    request.StartTime,
                    request.EndTime))
                .Returns(4000);

            _addedServicePriceCalculatorMock
                .Setup(x => x.CalculateAddedServicesPrice(services))
                .Returns(800);

            _orderRepositoryMock
                .Setup(x => x.CreateOrder(It.IsAny<OrderDomainEntity>()))
                .ReturnsAsync(createdOrder);

            // Act
            var result = await _service.CreateOrder(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(createdOrder.Id, result.Id);
            Assert.Equal(request.ConferenceRoomId, result.ConferenceRoomId);
            Assert.Equal(request.CustomerId, result.CustomerId);
            Assert.Equal(request.StartTime, result.StartTime);
            Assert.Equal(request.EndTime, result.EndTime);
            Assert.Equal(4800, result.TotalPrice);
            Assert.Equal("Reserved", result.Status);
            Assert.Equal(2, result.AddedServiceIds.Count);

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateOrder_ConferenceRoomNotFound_ThrowsArgumentException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync((ConferenceRoomDomainEntity?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateOrder(request));

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrder_ConferenceRoomInactive_ThrowsInvalidOperationException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            var room = CreateTestConferenceRoom();
            room.IsActive = false;

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateOrder(request));

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrder_CustomerNotFound_ThrowsArgumentException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            var room = CreateTestConferenceRoom();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            _userRepositoryMock
                .Setup(x => x.GetById(request.CustomerId))
                .ReturnsAsync((UserDomainEntity?)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateOrder(request));

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrder_OverlappingOrderExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            var room = CreateTestConferenceRoom();
            var customer = CreateTestCustomer();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            _userRepositoryMock
                .Setup(x => x.GetById(request.CustomerId))
                .ReturnsAsync(customer);

            _orderRepositoryMock
                .Setup(x => x.HasOverlappingOrder(
                    request.ConferenceRoomId,
                    request.StartTime,
                    request.EndTime))
                .ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateOrder(request));

            _addedServiceRepositoryMock.Verify(
                x => x.GetAddedServicesByIds(It.IsAny<List<long>>()),
                Times.Never);

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrder_ServiceNotFound_ThrowsArgumentException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            var room = CreateTestConferenceRoom();
            var customer = CreateTestCustomer();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            _userRepositoryMock
                .Setup(x => x.GetById(request.CustomerId))
                .ReturnsAsync(customer);

            _orderRepositoryMock
                .Setup(x => x.HasOverlappingOrder(
                    request.ConferenceRoomId,
                    request.StartTime,
                    request.EndTime))
                .ReturnsAsync(false);

            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _addedServiceRepositoryMock
                .Setup(x => x.GetAddedServicesByIds(request.AddedServiceIds))
                .ReturnsAsync(services);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.CreateOrder(request));

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateOrder_InactiveService_ThrowsInvalidOperationException()
        {
            // Arrange
            var request = CreateTestCreateOrderRequest();

            var room = CreateTestConferenceRoom();
            var customer = CreateTestCustomer();

            _conferenceRoomRepositoryMock
                .Setup(x => x.GetById(request.ConferenceRoomId))
                .ReturnsAsync(room);

            _userRepositoryMock
                .Setup(x => x.GetById(request.CustomerId))
                .ReturnsAsync(customer);

            _orderRepositoryMock
                .Setup(x => x.HasOverlappingOrder(
                    request.ConferenceRoomId,
                    request.StartTime,
                    request.EndTime))
                .ReturnsAsync(false);

            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500,
                    IsActive = false,
                    CreatedAt = DateTime.UtcNow
                },
                new AddedServiceDomainEntity
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };

            _addedServiceRepositoryMock
                .Setup(x => x.GetAddedServicesByIds(request.AddedServiceIds))
                .ReturnsAsync(services);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.CreateOrder(request));

            _orderRepositoryMock.Verify(
                x => x.CreateOrder(It.IsAny<OrderDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task GetOrderById_OrderExists_ReturnsOrderResponse()
        {
            // Arrange
            var order = CreateTestOrder();

            _orderRepositoryMock
                .Setup(x => x.GetOrderById(order.Id))
                .ReturnsAsync(order);

            // Act
            var result = await _service.GetOrderById(order.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(order.Id, result.Id);
            Assert.Equal(order.ConferenceRoomId, result.ConferenceRoomId);
            Assert.Equal(order.CustomerId, result.CustomerId);
            Assert.Equal(order.StartTime, result.StartTime);
            Assert.Equal(order.EndTime, result.EndTime);
            Assert.Equal(order.Receipt!.TotalAmount, result.TotalPrice);
            Assert.Equal(order.Status.ToString(), result.Status);

            Assert.Equal(2, result.AddedServiceIds.Count);
            Assert.Equal(
                order.OrderServices.Select(x => x.AddedServiceId),
                result.AddedServiceIds);
        }

        [Fact]
        public async Task GetOrderById_OrderNotFound_ReturnsNull()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(x => x.GetOrderById(999))
                .ReturnsAsync((OrderDomainEntity?)null);

            // Act
            var result = await _service.GetOrderById(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllOrders_OrdersExist_ReturnsOrderResponses()
        {
            // Arrange
            var orders = new List<OrderDomainEntity>
            {
                CreateTestOrder(1),
                CreateTestOrder(2)
            };

            _orderRepositoryMock
                .Setup(x => x.GetAllOrders())
                .ReturnsAsync(orders);

            // Act
            var result = (await _service.GetAllOrders()).ToList();

            // Assert
            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal(2, result[1].Id);

            Assert.Equal(
                orders[0].Receipt!.TotalAmount,
                result[0].TotalPrice);

            Assert.Equal(
                orders[1].Receipt!.TotalAmount,
                result[1].TotalPrice);
        }

        [Fact]
        public async Task GetAllOrders_NoOrders_ReturnsEmptyCollection()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(x => x.GetAllOrders())
                .ReturnsAsync(new List<OrderDomainEntity>());

            // Act
            var result = await _service.GetAllOrders();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task CancelOrder_OrderExists_CallsRepository()
        {
            // Arrange
            var order = CreateTestOrder();

            _orderRepositoryMock
                .Setup(x => x.GetOrderById(order.Id))
                .ReturnsAsync(order);

            _orderRepositoryMock
                .Setup(x => x.CancelOrder(order.Id))
                .ReturnsAsync(order);

            // Act
            await _service.CancelOrder(order.Id);

            // Assert
            _orderRepositoryMock.Verify(
                x => x.GetOrderById(order.Id),
                Times.Once);

            _orderRepositoryMock.Verify(
                x => x.CancelOrder(order.Id),
                Times.Once);
        }

        [Fact]
        public async Task CancelOrder_OrderNotFound_DoesNotCallCancelRepository()
        {
            // Arrange
            _orderRepositoryMock
                .Setup(x => x.GetOrderById(999))
                .ReturnsAsync((OrderDomainEntity?)null);

            // Act
            await _service.CancelOrder(999);

            // Assert
            _orderRepositoryMock.Verify(
                x => x.CancelOrder(999),
                Times.Never);
        }

      
    }
}

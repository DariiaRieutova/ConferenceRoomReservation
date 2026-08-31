using ConferenceRoomReservation.API.Services;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Contracts;
using ConferenceRoomReservation.Domain.ConferenceRoomDomain.Entities;
using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.RequestResponseModels.AddedServices;
using ConferenceRoomReservation.RequestResponseModels.ConferenceRoom;
using Moq;

namespace ConferenceRoomReservation.Tests.Services
{
    public class ConferenceRoomServiceTests
    {
        private readonly Mock<IConferenceRoomRepository> _conferenceRoomRepositoryMock;
        private readonly Mock<IAddedServiceRepository> _addedServiceRepositoryMock;
        private readonly ConferenceRoomService _service;

        public ConferenceRoomServiceTests()
        {
            _conferenceRoomRepositoryMock = new Mock<IConferenceRoomRepository>();
            _addedServiceRepositoryMock = new Mock<IAddedServiceRepository>();

            _service = new ConferenceRoomService(
                _conferenceRoomRepositoryMock.Object,
                _addedServiceRepositoryMock.Object);
        }

        [Fact]
        public async Task CreateConferenceRoom_ValidRequest_ReturnsCreatedRoom()
        {
            // Arrange
            var request = new CreateConferenceRoomRequest
            {
                Name = "Room A",
                Capacity = 50,
                PricePerHour = 2000,
                ExistingServiceIds = new List<long> { 1, 2 },
                NewServices = new List<CreateAddedServiceRequest>()
            };

            var existingServices = new List<AddedServiceDomainEntity>
            {
                new()
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500,
                    IsActive = true
                },
                new()
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300,
                    IsActive = true
                }
            };

            var createdRoom = new ConferenceRoomDomainEntity
            {
                Id = 10,
                Name = "Room A",
                Capacity = 50,
                PricePerHour = 2000,
                IsActive = true,
                AddedServices = existingServices
            };

            _addedServiceRepositoryMock
                .Setup(repository =>
                    repository.GetAddedServicesByIds(request.ExistingServiceIds))
                .ReturnsAsync(existingServices);

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.CreateNewConferenceRoom(
                        It.IsAny<ConferenceRoomDomainEntity>()))
                .ReturnsAsync(createdRoom);

            // Act
            var result = await _service.CreateConferenceRoom(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(10, result.Id);
            Assert.Equal("Room A", result.Name);
            Assert.Equal(50, result.Capacity);
            Assert.Equal(2000, result.PricePerHour);

            Assert.Equal(2, result.AddedServices.Count);
            Assert.Contains(result.AddedServices, service =>
                service.Id == 1 &&
                service.Name == "Projector" &&
                service.Price == 500);
            Assert.Contains(result.AddedServices, service =>
                service.Id == 2 &&
                service.Name == "Wi-Fi" &&
                service.Price == 300);

            _conferenceRoomRepositoryMock.Verify(
                repository =>
                    repository.CreateNewConferenceRoom(
                        It.IsAny<ConferenceRoomDomainEntity>()),
                Times.Once);
        }

        [Fact]
        public async Task CreateConferenceRoom_WithNewService_CreatesServiceAndAddsItToRoom()
        {
            // Arrange
            var request = new CreateConferenceRoomRequest
            {
                Name = "Room B",
                Capacity = 100,
                PricePerHour = 3500,
                ExistingServiceIds = new List<long>(),
                NewServices = new List<CreateAddedServiceRequest>
                {
                    new()
                    {
                        Name = "Sound",
                        Price = 700
                    }
                }
            };

            var createdService = new AddedServiceDomainEntity
            {
                Id = 3,
                Name = "Sound",
                Price = 700,
                IsActive = true
            };

            var createdRoom = new ConferenceRoomDomainEntity
            {
                Id = 20,
                Name = "Room B",
                Capacity = 100,
                PricePerHour = 3500,
                IsActive = true,
                AddedServices = new List<AddedServiceDomainEntity>
                {
                    createdService
                }
            };

            _addedServiceRepositoryMock
                .Setup(repository =>
                    repository.GetAddedServicesByIds(request.ExistingServiceIds))
                .ReturnsAsync(new List<AddedServiceDomainEntity>());

            _addedServiceRepositoryMock
                .Setup(repository =>
                    repository.CreateAddedService(
                        It.IsAny<AddedServiceDomainEntity>()))
                .ReturnsAsync(createdService);

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.CreateNewConferenceRoom(
                        It.IsAny<ConferenceRoomDomainEntity>()))
                .ReturnsAsync(createdRoom);

            // Act
            var result = await _service.CreateConferenceRoom(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(20, result.Id);
            Assert.Single(result.AddedServices);

            Assert.Equal(3, result.AddedServices[0].Id);
            Assert.Equal("Sound", result.AddedServices[0].Name);
            Assert.Equal(700, result.AddedServices[0].Price);

            _addedServiceRepositoryMock.Verify(
                repository =>
                    repository.CreateAddedService(
                        It.Is<AddedServiceDomainEntity>(service =>
                            service.Name == "Sound" &&
                            service.Price == 700)),
                Times.Once);
        }

        [Fact]
        public async Task UpdateConferenceRoom_WhenRoomDoesNotExist_ReturnsNull()
        {
            // Arrange
            var request = new UpdateConferenceRoomRequest
            {
                ConferenceRoomId = 999,
                Name = "Updated Room",
                Capacity = 100,
                PricePerHour = 3000,
                ExistingServiceIds = new List<long>(),
                NewServices = new List<CreateAddedServiceRequest>()
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.GetById(999))
                .ReturnsAsync((ConferenceRoomDomainEntity?)null);

            // Act
            var result = await _service.UpdateConferenceRoom(request);

            // Assert
            Assert.Null(result);

            _conferenceRoomRepositoryMock.Verify(
                repository =>
                    repository.UpdateConferenceRoomInfo(
                        It.IsAny<long>(),
                        It.IsAny<ConferenceRoomDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateConferenceRoom_ValidRequest_ReturnsUpdatedRoom()
        {
            // Arrange
            var request = new UpdateConferenceRoomRequest
            {
                ConferenceRoomId = 1,
                Name = "Updated Room",
                Capacity = 100,
                PricePerHour = 3000,
                ExistingServiceIds = new List<long> { 2 },
                NewServices = new List<CreateAddedServiceRequest>()
            };

            var existingRoom = new ConferenceRoomDomainEntity
            {
                Id = 1,
                Name = "Room A",
                Capacity = 50,
                PricePerHour = 2000,
                IsActive = true
            };

            var services = new List<AddedServiceDomainEntity>
            {
                new()
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300,
                    IsActive = true
                }
            };

            var updatedRoom = new ConferenceRoomDomainEntity
            {
                Id = 1,
                Name = "Updated Room",
                Capacity = 100,
                PricePerHour = 3000,
                IsActive = true,
                AddedServices = services
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.GetById(1))
                .ReturnsAsync(existingRoom);

            _addedServiceRepositoryMock
                .Setup(repository =>
                    repository.GetAddedServicesByIds(request.ExistingServiceIds))
                .ReturnsAsync(services);

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.UpdateConferenceRoomInfo(
                        1,
                        It.IsAny<ConferenceRoomDomainEntity>()))
                .ReturnsAsync(updatedRoom);

            // Act
            var result = await _service.UpdateConferenceRoom(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Updated Room", result.Name);
            Assert.Equal(100, result.Capacity);
            Assert.Equal(3000, result.PricePerHour);

            Assert.Single(result.AddedServices);
            Assert.Equal(2, result.AddedServices[0].Id);

            _conferenceRoomRepositoryMock.Verify(
                repository =>
                    repository.UpdateConferenceRoomInfo(
                        1,
                        It.IsAny<ConferenceRoomDomainEntity>()),
                Times.Once);
        }

        [Fact]
        public async Task DeactivateConferenceRoom_WhenRoomExists_ReturnsSuccessResponse()
        {
            // Arrange
            var request = new DeactivateConferenceRoomRequest
            {
                ConferenceRoomId = 1
            };

            var deactivatedRoom = new ConferenceRoomDomainEntity
            {
                Id = 1,
                Name = "Room A",
                Capacity = 50,
                PricePerHour = 2000,
                IsActive = false
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.DeactivateConferenceRoom(1))
                .ReturnsAsync(deactivatedRoom);

            // Act
            var result = await _service.DeactivateConferenceRoom(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.ConferenceRoomId);
            Assert.Equal(
                "Conference room deactivated successfully",
                result.Message);
        }

        [Fact]
        public async Task DeactivateConferenceRoom_WhenRoomDoesNotExist_ReturnsNull()
        {
            // Arrange
            var request = new DeactivateConferenceRoomRequest
            {
                ConferenceRoomId = 999
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.DeactivateConferenceRoom(999))
                .ReturnsAsync((ConferenceRoomDomainEntity?)null);

            // Act
            var result = await _service.DeactivateConferenceRoom(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task SearchAvailableConferenceRooms_ReturnsAvailableRooms()
        {
            // Arrange
            var request = new SearchAvailableConferenceRoomsRequest
            {
                StartTime = new DateTime(2026, 9, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 9, 1, 14, 0, 0),
                Capacity = 50
            };

            var rooms = new List<ConferenceRoomDomainEntity>
            {
                new()
                {
                    Id = 1,
                    Name = "Room A",
                    Capacity = 50,
                    PricePerHour = 2000,
                    IsActive = true,
                    AddedServices = new List<AddedServiceDomainEntity>
                    {
                        new()
                        {
                            Id = 1,
                            Name = "Projector",
                            Price = 500
                        }
                    }
                },
                new()
                {
                    Id = 2,
                    Name = "Room B",
                    Capacity = 100,
                    PricePerHour = 3500,
                    IsActive = true,
                    AddedServices = new List<AddedServiceDomainEntity>()
                }
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.SearchAvailableConferenceRooms(
                        request.StartTime,
                        request.EndTime,
                        50))
                .ReturnsAsync(rooms);

            // Act
            var result =
                await _service.SearchAvailableConferenceRooms(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.ConferenceRooms.Count);

            Assert.Equal(1, result.ConferenceRooms[0].Id);
            Assert.Equal("Room A", result.ConferenceRooms[0].Name);
            Assert.Equal(50, result.ConferenceRooms[0].Capacity);
            Assert.Equal(2000, result.ConferenceRooms[0].PricePerHour);

            Assert.Single(result.ConferenceRooms[0].AddedServices);
            Assert.Equal(
                "Projector",
                result.ConferenceRooms[0].AddedServices[0].Name);

            Assert.Equal(2, result.ConferenceRooms[1].Id);
            Assert.Equal("Room B", result.ConferenceRooms[1].Name);
        }

        [Fact]
        public async Task SearchAvailableConferenceRooms_WhenNoRoomsAvailable_ReturnsEmptyList()
        {
            // Arrange
            var request = new SearchAvailableConferenceRoomsRequest
            {
                StartTime = new DateTime(2026, 9, 1, 10, 0, 0),
                EndTime = new DateTime(2026, 9, 1, 14, 0, 0),
                Capacity = 50
            };

            _conferenceRoomRepositoryMock
                .Setup(repository =>
                    repository.SearchAvailableConferenceRooms(
                        request.StartTime,
                        request.EndTime,
                        50))
                .ReturnsAsync(new List<ConferenceRoomDomainEntity>());

            // Act
            var result =
                await _service.SearchAvailableConferenceRooms(request);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.ConferenceRooms);
        }
    }
}
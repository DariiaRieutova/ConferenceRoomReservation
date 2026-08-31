using ConferenceRoomReservation.API.Services;
using ConferenceRoomReservation.Domain.OrderDomain.Contracts;
using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.RequestResponseModels.AddedServices;
using Moq;

namespace ConferenceRoomReservation.Test.UnitTests.Services
{
    public class AddedServiceServiceTests
    {
        private readonly Mock<IAddedServiceRepository> _repositoryMock;
        private readonly AddedServiceService _service;

        public AddedServiceServiceTests()
        {
            _repositoryMock = new Mock<IAddedServiceRepository>();
            _service = new AddedServiceService(_repositoryMock.Object);
        }

        [Fact]
        public async Task CreateAddedService_ValidRequest_ReturnsCreatedService()
        {
            // Arrange
            var request = new CreateAddedServiceRequest
            {
                Name = "Projector",
                Price = 500
            };

            var createdService = new AddedServiceDomainEntity
            {
                Id = 1,
                Name = "Projector",
                Price = 500,
                IsActive = true
            };

            _repositoryMock
                .Setup(repository => repository.CreateAddedService(
                    It.IsAny<AddedServiceDomainEntity>()))
                .ReturnsAsync(createdService);

            // Act
            var result = await _service.CreateAddedService(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Projector", result.Name);
            Assert.Equal(500, result.Price);
        }

        [Fact]
        public async Task GetAllAddedServices_ReturnsAllServices()
        {
            // Arrange
            var services = new List<AddedServiceDomainEntity>
            {
                new()
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500
                },
                new()
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300
                },
                new()
                {
                    Id = 3,
                    Name = "Sound",
                    Price = 700
                }
            };

            _repositoryMock
                .Setup(repository => repository.GetAllAddedServices())
                .ReturnsAsync(services);

            // Act
            var result = await _service.GetAllAddedServices();

            // Assert
            Assert.Equal(3, result.Count);

            Assert.Contains(result, service =>
                service.Id == 1 &&
                service.Name == "Projector" &&
                service.Price == 500);

            Assert.Contains(result, service =>
                service.Id == 2 &&
                service.Name == "Wi-Fi" &&
                service.Price == 300);

            Assert.Contains(result, service =>
                service.Id == 3 &&
                service.Name == "Sound" &&
                service.Price == 700);
        }

        [Fact]
        public async Task GetAllAddedServices_WhenRepositoryReturnsEmpty_ReturnsEmptyList()
        {
            // Arrange
            _repositoryMock
                .Setup(repository => repository.GetAllAddedServices())
                .ReturnsAsync(new List<AddedServiceDomainEntity>());

            // Act
            var result = await _service.GetAllAddedServices();

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAddedServicesByIds_ReturnsRequestedServices()
        {
            // Arrange
            var ids = new List<long> { 1, 2 };

            var services = new List<AddedServiceDomainEntity>
            {
                new()
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500
                },
                new()
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300
                }
            };

            _repositoryMock
                .Setup(repository => repository.GetAddedServicesByIds(ids))
                .ReturnsAsync(services);

            // Act
            var result = await _service.GetAddedServicesByIds(ids);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(2, result[1].Id);
        }

        [Fact]
        public async Task UpdateAddedService_WhenServiceExists_ReturnsUpdatedService()
        {
            // Arrange
            var request = new UpdateAddedServiceRequest
            {
                Id = 1,
                NewName = "Updated Projector",
                NewPrice = 600
            };

            var existingService = new AddedServiceDomainEntity
            {
                Id = 1,
                Name = "Projector",
                Price = 500
            };

            var updatedService = new AddedServiceDomainEntity
            {
                Id = 1,
                Name = "Updated Projector",
                Price = 600
            };

            _repositoryMock
                .Setup(repository => repository.GetAddedServiceById(1))
                .ReturnsAsync(existingService);

            _repositoryMock
                .Setup(repository => repository.UpdateAddedService(
                    1,
                    It.IsAny<AddedServiceDomainEntity>()))
                .ReturnsAsync(updatedService);

            // Act
            var result = await _service.UpdateAddedService(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("Updated Projector", result.Name);
            Assert.Equal(600, result.Price);
        }

        [Fact]
        public async Task UpdateAddedService_WhenServiceDoesNotExist_ReturnsNull()
        {
            // Arrange
            var request = new UpdateAddedServiceRequest
            {
                Id = 999,
                NewName = "Projector",
                NewPrice = 500
            };

            _repositoryMock
                .Setup(repository => repository.GetAddedServiceById(999))
                .ReturnsAsync((AddedServiceDomainEntity?)null);

            // Act
            var result = await _service.UpdateAddedService(request);

            // Assert
            Assert.Null(result);

            _repositoryMock.Verify(
                repository => repository.UpdateAddedService(
                    It.IsAny<long>(),
                    It.IsAny<AddedServiceDomainEntity>()),
                Times.Never);
        }

        [Fact]
        public async Task DeactivateAddedService_WhenServiceExists_ReturnsSuccessResponse()
        {
            // Arrange
            var request = new DeactivateAddedServiceRequest
            {
                Id = 1
            };

            var deactivatedService = new AddedServiceDomainEntity
            {
                Id = 1,
                Name = "Projector",
                Price = 500,
                IsActive = false
            };

            _repositoryMock
                .Setup(repository => repository.DeactivateAddedService(1))
                .ReturnsAsync(deactivatedService);

            // Act
            var result = await _service.DeactivateAddedService(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(
                "Added service deactivated successfully",
                result.Message);
        }

        [Fact]
        public async Task DeactivateAddedService_WhenServiceDoesNotExist_ReturnsNull()
        {
            // Arrange
            var request = new DeactivateAddedServiceRequest
            {
                Id = 999
            };

            _repositoryMock
                .Setup(repository => repository.DeactivateAddedService(999))
                .ReturnsAsync((AddedServiceDomainEntity?)null);

            // Act
            var result = await _service.DeactivateAddedService(request);

            // Assert
            Assert.Null(result);
        }
    }
}
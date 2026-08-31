using ConferenceRoomReservation.Domain.OrderDomain.Entities;
using ConferenceRoomReservation.Domain.OrderDomain.Services;

namespace ConferenceRoomReservation.Test.UnitTests.Calculators
{
    public class AddedServicePriceCalculatorTests
    {
        private readonly AddedServicePriceCalculator _calculator;

        public AddedServicePriceCalculatorTests()
        {
            _calculator = new AddedServicePriceCalculator();
        }

        [Fact]
        public void CalculateAddedServicesPrice_MultipleServices_ReturnsTotalPrice()
        {
            // Arrange
            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity()
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500
                },
                new AddedServiceDomainEntity()
                {
                    Id = 2,
                    Name = "Wi-Fi",
                    Price = 300
                },
                new AddedServiceDomainEntity()
                {
                    Id = 3,
                    Name = "Sound",
                    Price = 700
                }
            };

            // Act
            var result = _calculator.CalculateAddedServicesPrice(services);

            // Assert
            Assert.Equal(1500, result);
        }

        [Fact]
        public void CalculateAddedServicesPrice_SingleService_ReturnsServicePrice()
        {
            // Arrange
            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity()
                {
                    Id = 1,
                    Name = "Projector",
                    Price = 500
                }
            };

            // Act
            var result = _calculator.CalculateAddedServicesPrice(services);

            // Assert
            Assert.Equal(500, result);
        }

        [Fact]
        public void CalculateAddedServicesPrice_EmptyCollection_ReturnsZero()
        {
            // Arrange
            var services = new List<AddedServiceDomainEntity>();

            // Act
            var result = _calculator.CalculateAddedServicesPrice(services);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public void CalculateAddedServicesPrice_ServiceWithZeroPrice_ReturnsZero()
        {
            // Arrange
            var services = new List<AddedServiceDomainEntity>
            {
                new AddedServiceDomainEntity()
                {
                    Id = 1,
                    Name = "Free Wi-Fi",
                    Price = 0
                }
            };

            // Act
            var result = _calculator.CalculateAddedServicesPrice(services);

            // Assert
            Assert.Equal(0, result);
        }
    }
}
using ConferenceRoomReservation.Domain.Services.Calculators;

namespace ConferenceRoomReservation.Test.UnitTests.Calculators
{
    public class RentalPriceCalculatorTests
    {
        private readonly RentalPriceCalculator _calculator;

        public RentalPriceCalculatorTests()
        {
            _calculator = new RentalPriceCalculator();
        }

        [Fact]
        public void CalculateRentalPrice_StandardHours_ReturnsBasePrice()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 9, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 12, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(6000, result);
        }

        [Fact]
        public void CalculateRentalPrice_MorningHours_AppliesTenPercentDiscount()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 6, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 9, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(5400, result);
        }

        [Fact]
        public void CalculateRentalPrice_EveningHours_AppliesTwentyPercentDiscount()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 18, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 21, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(4800, result);
        }

        [Fact]
        public void CalculateRentalPrice_PeakHours_AppliesFifteenPercentSurcharge()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 12, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 14, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(4600, result);
        }

        [Fact]
        public void CalculateRentalPrice_CrossesDifferentRates_CalculatesEachHourSeparately()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 11, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 15, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(8600, result);
        }

        [Fact]
        public void CalculateRentalPrice_MixedMorningAndStandardHours_CalculatesCorrectly()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 8, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 10, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(3800, result);
        }

        [Fact]
        public void CalculateRentalPrice_MixedStandardAndEveningHours_CalculatesCorrectly()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 17, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 20, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(5200, result);
        }

        [Fact]
        public void CalculateRentalPrice_ExactlyOneHour_ReturnsPriceForOneHour()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 10, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 11, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(2000, result);
        }

        [Fact]
        public void CalculateRentalPrice_StartBeforeSix_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 5, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 7, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_EndAfterTwentyThree_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 21, 0, 0);
            var endTime = new DateTime(2026, 9, 2, 0, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_StartAfterEnd_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 14, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 12, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_DurationLessThanOneHour_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 10, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 10, 30, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_StartNotFullHour_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 10, 30, 0);
            var endTime = new DateTime(2026, 9, 1, 12, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_EndNotFullHour_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 10, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 12, 30, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_NegativePrice_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = -2000;
            var startTime = new DateTime(2026, 9, 1, 10, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 12, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }

        [Fact]
        public void CalculateRentalPrice_StartAtSix_IsAllowed()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 6, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 7, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(1800, result);
        }

        [Fact]
        public void CalculateRentalPrice_EndAtTwentyThree_IsAllowed()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 22, 0, 0);
            var endTime = new DateTime(2026, 9, 1, 23, 0, 0);

            // Act
            var result = _calculator.CalculateRentalPrice(
                pricePerHour,
                startTime,
                endTime);

            // Assert
            Assert.Equal(1600, result);
        }

        [Fact]
        public void CalculateRentalPrice_CrossesMidnight_ThrowsArgumentException()
        {
            // Arrange
            decimal pricePerHour = 2000;
            var startTime = new DateTime(2026, 9, 1, 22, 0, 0);
            var endTime = new DateTime(2026, 9, 2, 1, 0, 0);

            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                _calculator.CalculateRentalPrice(
                    pricePerHour,
                    startTime,
                    endTime));
        }
    }
}

using Xunit;
using BuggyApp;

namespace BuggyApp.Tests
{
    public class CustomerServiceTests
    {
        [Fact]
        public void GetCity_WhenIdIsNotFound_ReturnsUnknown()
        {
            // Arrange
            var service = new CustomerService();

            // Act
            var result = service.GetCity(99);

            // Assert
            Assert.Equal("Unknown", result);
        }

        [Fact]
        public void GetCity_WhenAddressIsNull_ReturnsUnknown()
        {
            // Arrange
            var service = new CustomerService();

            // Act
            var result = service.GetCity(2);

            // Assert
            Assert.Equal("Unknown", result);
        }

        [Fact]
        public void GetCity_WhenAddressIsPresent_ReturnsCityName()
        {
            // Arrange
            var service = new CustomerService();

            // Act
            var result = service.GetCity(1);

            // Assert
            Assert.Equal("Indore", result);
        }
    }
}
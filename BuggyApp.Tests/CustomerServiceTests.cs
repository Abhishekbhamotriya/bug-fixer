using Xunit;
using BuggyApp;

namespace BuggyApp.Tests
{
    public class CustomerServiceTests
    {
        [Fact]
        public void GetCity_ReturnsCity_WhenAddressExists()
        {
            var service = new CustomerService();
            var result = service.GetCity(1);
            Assert.Equal("Indore", result);
        }

        [Fact]
        public void GetCity_ReturnsUnknown_WhenAddressIsNull()
        {
            var service = new CustomerService();
            // ID 2 exists but has a null address
            var result = service.GetCity(2);
            Assert.Equal("Unknown", result);
        }

        [Fact]
        public void GetCity_ReturnsUnknown_WhenCustomerDoesNotExist()
        {
            var service = new CustomerService();
            // ID 99 does not exist in the dictionary
            var result = service.GetCity(99);
            Assert.Equal("Unknown", result);
        }
    }
}
using Xunit;
using BuggyApp;

namespace BuggyApp.Tests
{
    public class CustomerServiceTests
    {        [Fact]
        public void GetCity_ReturnsCity_WhenValidIdAndAddressProvided()
        {            var service = new CustomerService();
            var result = service.GetCity(1);
            Assert.Equal("Indore", result);
        }

        [Fact]
        public void GetCity_ReturnsUnknown_WhenAddressIsNull()
        {            var service = new CustomerService();
            var result = service.GetCity(2);
            Assert.Equal("Unknown", result);
        }

        [Fact]
        public void GetCity_ReturnsUnknown_WhenIdIsMissing()
        {            var service = new CustomerService();
            var result = service.GetCity(99);
            Assert.Equal("Unknown", result);
        }
    }
}
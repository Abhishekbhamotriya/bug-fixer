using Xunit;
using BuggyApp;

namespace BuggyApp.Tests
{
    public class CustomerServiceTests
    {        [Fact]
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
        // This call crashed in the buggy version with NullReferenceException
        var result = service.GetCity(2);
        Assert.Equal("Unknown", result);
    }

    [Fact]
    public void GetCity_ReturnsUnknown_WhenIdDoesNotExist()
    {
        var service = new CustomerService();
        // This call would have thrown KeyNotFoundException or NRE in the buggy version
        var result = service.GetCity(99);
        Assert.Equal("Unknown", result);
    }
    }
}
using System.Collections.Generic;

namespace BuggyApp
{
    public record Address(string City);
    public record Customer(string Name, Address? Address);

    public class CustomerService
    {
        private readonly Dictionary<int, Customer> _customers = new()
        {
            [1] = new Customer("Ravi", new Address("Indore")),
            [2] = new Customer("Neha", null)   
        };

        public string GetCity(int id) => _customers.GetValueOrDefault(id)?.Address?.City ?? "Unknown"; 
    }
}
namespace BuggyApp
{
    public record Address(string City);
    public record Customer(string Name, Address? Address);

    public class CustomerService
    {        private readonly System.Collections.Generic.Dictionary<int, Customer> _customers = new()
        {
            [1] = new Customer("Ravi", new Address("Indore")),
            [2] = new Customer("Neha", null)   
        };

        public string GetCity(int id) => _customers.TryGetValue(id, out var customer) ? customer.Address?.City ?? "Unknown" : "Unknown"; 
    }
}
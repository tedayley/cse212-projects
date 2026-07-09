/// <summary>
/// Maintain a Customer Service Queue.  Allows new customers to be 
/// added and allows customers to be serviced.
/// </summary>
public class CustomerService {
    public static void Run(){
        // Test 1
        // Scenario: Create queue with invalid size (0)
        // Expected Result: Queue defaults to size 10
        Console.WriteLine("Test 1");
        var cs1 = new CustomerService(0);
        Console.WriteLine(cs1);
        // Defect Found: None

        Console.WriteLine("=================");

        // Test 2
        // Scenario: Create queue with valid size
        // Expected Result: Queue size should be 5
        Console.WriteLine("Test 2");
        var cs2 = new CustomerService(5);
        Console.WriteLine(cs2);
        // Defect Found: None

        Console.WriteLine("=================");

        // Test 3
        // Scenario: Add a customer
        // Expected Result: Customer added and queue size becomes 1
        Console.WriteLine("Test 3");
        var cs3 = new CustomerService(5);

        // Manually enter:
        // John Smith
        // A123
        // Password Reset
        cs3.AddNewCustomer();
        Console.WriteLine(cs3);

        // Defect Found: None

        Console.WriteLine("=================");

        // Test 4
        // Scenario: Fill queue and attempt to add one more customer
        // Expected Result: Error message displayed
        Console.WriteLine("Test 4");
        var cs4 = new CustomerService(2);

        // Enter three customers
        cs4.AddNewCustomer();
        cs4.AddNewCustomer();
        cs4.AddNewCustomer();

        Console.WriteLine(cs4);

        // Defect Found:
        // Queue allows one extra customer because
        // AddNewCustomer uses > instead of >=

        Console.WriteLine("=================");

        // Test 5
        // Scenario: Serve customer from queue containing two customers
        // Expected Result: First customer added is displayed and removed
        Console.WriteLine("Test 5");
        var cs5 = new CustomerService(5);

        cs5.AddNewCustomer();
        cs5.AddNewCustomer();

        cs5.ServeCustomer();
        Console.WriteLine(cs5);

        // Defect Found:
        // ServeCustomer removes first customer before displaying it,
        // causing the second customer to be displayed.

        Console.WriteLine("=================");

        // Test 6
        // Scenario: Serve customer when queue is empty
        // Expected Result: Error message displayed
        Console.WriteLine("Test 6");
        var cs6 = new CustomerService(5);

        cs6.ServeCustomer();

        // Defect Found:
        // ArgumentOutOfRangeException occurs because
        // queue is empty and RemoveAt(0) is called.
    }
    private readonly List<Customer> _queue = new();
    private readonly int _maxSize;

    public CustomerService(int maxSize) {
        if (maxSize <= 0)
            _maxSize = 10;
        else
            _maxSize = maxSize;
    }

    /// <summary>
    /// Defines a Customer record for the service queue.
    /// This is an inner class.  Its real name is CustomerService.Customer
    /// </summary>
    private class Customer {
        public Customer(string name, string accountId, string problem) {
            Name = name;
            AccountId = accountId;
            Problem = problem;
        }

        private string Name { get; }
        private string AccountId { get; }
        private string Problem { get; }

        public override string ToString() {
            return $"{Name} ({AccountId})  : {Problem}";
        }
    }

    /// <summary>
    /// Prompt the user for the customer and problem information.  Put the 
    /// new record into the queue.
    /// </summary>
    private void AddNewCustomer() {
        // Verify there is room in the service queue
        if (_queue.Count >= _maxSize) {
            Console.WriteLine("Maximum Number of Customers in Queue.");
            return;
        }

        Console.Write("Customer Name: ");
        var name = Console.ReadLine()!.Trim();
        Console.Write("Account Id: ");
        var accountId = Console.ReadLine()!.Trim();
        Console.Write("Problem: ");
        var problem = Console.ReadLine()!.Trim();

        // Create the customer object and add it to the queue
        var customer = new Customer(name, accountId, problem);
        _queue.Add(customer);
    }

    /// <summary>
    /// Dequeue the next customer and display the information.
    /// </summary>
    private void ServeCustomer() {
        if (_queue.Count == 0){
            Console.WriteLine("No customers in queue.");
            return;}
        
        var customer = _queue[0];
        _queue.RemoveAt(0);
        Console.WriteLine(customer);
    }

    /// <summary>
    /// Support the WriteLine function to provide a string representation of the
    /// customer service queue object. This is useful for debugging. If you have a 
    /// CustomerService object called cs, then you run Console.WriteLine(cs) to
    /// see the contents.
    /// </summary>
    /// <returns>A string representation of the queue</returns>
    public override string ToString() {
        return $"[size={_queue.Count} max_size={_maxSize} => " + string.Join(", ", _queue) + "]";
    }
}
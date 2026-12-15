class Program
{
    static void Main(string[] args)
    {
        Order order1 = new Order(new Customer("John Smith",
            new Address("123 Main St", "Rexburg", "ID", "USA")));
        order1.AddProduct(new Product("Notebook", "NB-100", 3.50m, 4));
        order1.AddProduct(new Product("Pen Pack", "PN-220", 5.25m, 2));
        order1.AddProduct(new Product("Backpack", "BP-310", 39.99m, 1));

        Order order2 = new Order(new Customer("Maria Lopez",
            new Address("Av. Reforma 250", "Mexico City", "CDMX", "Mexico")));
        order2.AddProduct(new Product("Headphones", "HP-450", 59.99m, 1));
        order2.AddProduct(new Product("USB Cable", "UC-120", 7.99m, 3));

        List<Order> orders = new List<Order> { order1, order2 };

        int number = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"===== Order {number} =====");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalCost():0.00}");
            Console.WriteLine();
            number++;
        }
    }
}

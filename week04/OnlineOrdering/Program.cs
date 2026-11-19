using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        // Order 1: Domestic (USA)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Jordan Miller", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "KB-104", 79.99, 1));
        order1.AddProduct(new Product("Braided USB-C Cable", "CB-012", 12.50, 2));
        order1.AddProduct(new Product("Desk Mat XL", "DM-300", 24.00, 1));
        orders.Add(order1);

        // Order 2: International (Outside USA)
        Address address2 = new Address("Av. Hidalgo 145", "Chalco", "Estado de Mexico", "Mexico");
        Customer customer2 = new Customer("Mateo Alvarez", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Digital Multimeter", "MT-501", 45.00, 1));
        order2.AddProduct(new Product("Precision Screwdriver Set", "SD-088", 18.75, 2));
        orders.Add(order2);

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"ORDER #{orderNumber}");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Price: ${order.CalculateTotalCost():F2}");
            orderNumber++;
        }
        Console.WriteLine("==================================================");
    }
}
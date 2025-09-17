using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("What did you buy?");
        string product = Console.ReadLine()!;

        double price;
        Console.WriteLine("How much did it cost per piece?");
        while (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
        {
            Console.WriteLine("Please enter a valid positive number for the price.");
        }

        int quantity;
        Console.WriteLine("How many pieces did you buy?");
        while (!int.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
        {
            Console.WriteLine("Please enter a valid positive integer for the quantity.");
        }

        double tax;
        Console.WriteLine("How much is the tax rate? (default is 25%)");
        while(!double.TryParse(Console.ReadLine(), out tax))
        {
            Console.WriteLine("Please enter a valid number for the tax rate. eg. 25 for 25%");
        }

        double total = calculateTotal(product, price, quantity, tax);
        Console.WriteLine($"The total cost for {quantity} {product}(s) is {total:F2} including tax. ");
    }
    static double calculateTotal(string product, double price, int quantity, double tax = 25)
    {
        double total = (price * quantity) * ((100 + tax) /100);
        return total;
    }
}
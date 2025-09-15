using System;

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("What did you buy?");

        string product = Console.ReadLine()!;

        Console.WriteLine("How much did it cost per piece?");
        double price = double.Parse(Console.ReadLine()!);

        Console.WriteLine("How many pieces did you buy?");
        int quantity = int.Parse(Console.ReadLine()!);

        double total = calculateTotal(product, price, quantity);
        Console.WriteLine($"The total cost for {quantity} {product}(s) is {total} including tax. ");


    }
    static double calculateTotal(string product, double price, int quantity, double tax = 0.25)
    {
        double total = (price * quantity) * (1 + tax);
        return total;
    }
}

// 1+ VAT
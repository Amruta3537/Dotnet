using System;
using System.Collections.Generic;

// Delegate Declaration
delegate int Calculator(int a, int b);
delegate void ShowMessage();

class Program
{
    // Normal Methods
    static int Add(int a, int b)
    {
        return a + b;
    }

    static int Subtract(int a, int b)
    {
        return a - b;
    }

    static int Multiply(int a, int b)
    {
        return a * b;
    }

    static void Message1()
    {
        Console.WriteLine("Hello from Message 1");
    }

    static void Message2()
    {
        Console.WriteLine("Hello from Message 2");
    }

    static void Main(string[] args)
    {



        // 1. Calculator using Delegate

        Calculator calc;

        calc = Add;
        Console.WriteLine("Addition: " + calc(10, 5));

        calc = Subtract;
        Console.WriteLine("Subtraction: " + calc(10, 5));

        calc = Multiply;
        Console.WriteLine("Multiplication: " + calc(10, 5));


        // 2. Multicast Delegate

        Console.WriteLine("\nMulticast Delegate Output:");

        ShowMessage msg = Message1;
        msg += Message2;

        msg();

        // 3. Lambda Expression

        Calculator addLambda = (a, b) => a + b;
        Console.WriteLine("\nLambda Addition: " + addLambda(20, 30));


        // 4. Sort List using Lambda

        List<int> numbers = new List<int>() { 5, 2, 8, 1, 9, 3 };

        numbers.Sort((a, b) => a.CompareTo(b));

        Console.WriteLine("\nSorted Numbers:");
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }

        Console.ReadLine();
    }
}




// Where delegate and lambda used in company level
// Event handling
// Callback methods
// LINQ queries
// Task parallel programming
// UI button click events


// What are LINQ Queries

// LINQ = Language Integrated Query.
// Used to query collections, arrays, databases.
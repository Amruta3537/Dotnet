using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Example 1: Lambda for Addition
        Func<int, int, int> add = (a, b) => a + b;
        Console.WriteLine("Addition: " + add(10, 20));

        // Example 2: Lambda for Square
        Func<int, int> square = x => x * x;
        Console.WriteLine("Square: " + square(5));

        // Example 3: Lambda with List Filtering
        List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6 };

        var evenNumbers = numbers.Where(x => x % 2 == 0);

        Console.WriteLine("Even Numbers:");
        foreach (var num in evenNumbers)
        {
            Console.WriteLine(num);
        }

        // Example 4: Lambda for Sorting
        numbers.Sort((a, b) => a.CompareTo(b));

        Console.WriteLine("Sorted Numbers:");
        foreach (var num in numbers)
        {
            Console.WriteLine(num);
        }

        Console.ReadLine();
    }
}


// Where lambda expressions are used in companies
// LINQ queries
// Sorting data
// Filtering records
// Event handling
// Async programming
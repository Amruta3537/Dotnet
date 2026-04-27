using System;

// Generic Class
class Box<T>
{
    private T value;

    public Box(T val)
    {
        value = val;
    }

    public void Display()
    {
        Console.WriteLine("Stored Value: " + value);
    }
}

// Generic Method
class Program
{
    // Generic Method
    static void ShowData<T>(T data)
    {
        Console.WriteLine("Data: " + data);
    }

    static void Main(string[] args)
    {
        // Generic Class with int
        Box<int> obj1 = new Box<int>(100);
        obj1.Display();

        // Generic Class with string
        Box<string> obj2 = new Box<string>("Hello Generics");
        obj2.Display();

        // Calling Generic Method
        ShowData<int>(500);
        ShowData<string>("Welcome to C#");

        Console.ReadLine();
    }
}



// Real Time Use of Generics :
// Collections like List<T>, Dictionary<TKey,TValue>
// Reusable classes and methods
// Database repositories
// APIs handling different data types


// Why companies use Generics :
// Code reusability
// Type safety
// Better performance
// Easy maintenance
// Reduces duplicate code
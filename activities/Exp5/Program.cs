using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    // Method 1
    static void Method1()
    {
        Console.WriteLine("Method1 Started");
        Thread.Sleep(3000);   // 3 seconds delay
        Console.WriteLine("Method1 Completed");
    }

    // Method 2
    static void Method2()
    {
        Console.WriteLine("Method2 Started");
        Thread.Sleep(2000);   // 2 seconds delay
        Console.WriteLine("Method2 Completed");
    }

    // Async Method 1
    static async Task AsyncMethod1()
    {
        Console.WriteLine("Async Method1 Started");
        await Task.Delay(3000);
        Console.WriteLine("Async Method1 Completed");
    }

    // Async Method 2
    static async Task AsyncMethod2()
    {
        Console.WriteLine("Async Method2 Started");
        await Task.Delay(2000); //Thread.Sleep() blocks thread
                                //Task.Delay() does not block thread
        Console.WriteLine("Async Method2 Completed");
    }

    static async Task Main(string[] args)
    {
       

        
        // 1. Synchronous Execution
       
        Stopwatch sw1 = new Stopwatch();

        sw1.Start();

        Method1();
        Method2();

        sw1.Stop();

        Console.WriteLine("Synchronous Time: " + sw1.ElapsedMilliseconds + " ms");

      
        // 2. Asynchronous Execution
        
        Stopwatch sw2 = new Stopwatch();

        sw2.Start();

        Task t1 = AsyncMethod1();
        Task t2 = AsyncMethod2();

        await Task.WhenAll(t1, t2);   //Runs simultaneously and saves time.

        sw2.Stop();

        Console.WriteLine("Asynchronous Time: " + sw2.ElapsedMilliseconds + " ms");

        Console.ReadLine();
    }
}
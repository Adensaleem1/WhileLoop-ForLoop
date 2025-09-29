using System;

namespace WhileLoopAndForLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            // Welcome message
            Console.WriteLine("Welcome to While Loop and For Loop demonstration!");

            // Declare variables
            int a = 0;
            int b = 5;

            // While Loop Example
            Console.WriteLine("\n--- While Loop Example ---");
            while (a < b)
            {
                Console.WriteLine("Value of a: " + a);
                a++; // increment a by 1
            }
            Console.WriteLine("While loop completed!\n");

            // For Loop Example
            Console.WriteLine("--- For Loop Example ---");
            for (int k = 0; k < 3; k++)
            {
                Console.WriteLine("This is loop iteration number: " + k);
            }
            Console.WriteLine("For loop completed!\n");

            // While Loop with User Input Example
            Console.WriteLine("--- While Loop with User Input ---");
            int x, y, total;
            string choice = "y";

            while (choice == "y")
            {
                Console.Write("Enter first number: ");
                x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter second number: ");
                y = Convert.ToInt32(Console.ReadLine());

                total = x + y;
                Console.WriteLine("The total is: " + total);

                Console.Write("Do you want to add two more numbers? (y/n): ");
                choice = (Console.ReadLine() ?? "n").ToLower();  // safe from null
            }

            Console.WriteLine("You are done!");
            Console.ReadKey(); // Keeps console open until key pressed
        }
    }
}

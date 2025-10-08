using System;
using System.Reflection.Metadata.Ecma335;

internal partial class Program  
{
    public Program()
    {
    }

    private static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("---calculator---");
            Console.WriteLine("1) Add 2) Sub 3) Mul 4) Div Q) Quit:");
            Console.WriteLine("Enter your choice:");
            string? choice = Console.ReadLine();
            if (choice == "Q" || choice == "q" || string.IsNullOrEmpty(choice))
            {
                Console.WriteLine("Exiting the program");
                break;
            }

            Console.WriteLine("enter value of a:");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Invalid input");
                continue;
            }

            Console.WriteLine("enter value of b:");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Invalid input");
                continue;
            }
            double result = 0; 
            bool validOperation = true;
            switch (choice)
            {
                case "1":
                    result = a + b;
                    break;
                case "2":
                    result = a - b;
                    break;
                case "3":
                    result = a * b;
                    break;
                case "4":
                    if (b != 0)
                        result = a / b;
                    else
                    {
                        Console.WriteLine("Cannot divide by zero");
                        validOperation = false;
                    }
                    break;
                default:
                    Console.WriteLine("Invalid choice");
                    validOperation = false;
                    break;
            }
            if (validOperation)
            {
                Console.WriteLine($"Result = {result}");
            }
        }
    }
}
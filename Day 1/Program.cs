using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Example List
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // For loop
        Console.WriteLine("Using For Loop:");
        for (int i = 0; i < numbers.Count; i++)
        {
            Console.WriteLine($"Number {numbers[i]} multiplied by 2 is {numbers[i] * 2}");
        }

        // While loop
        Console.WriteLine("\nUsing While Loop:");
        int index = 0;
        while (index < numbers.Count)
        {
            if (numbers[index] % 2 != 0)
            {
                Console.WriteLine($"{numbers[index]} is odd.");
            }
            index++;
        }

        // Do-while loop
        Console.WriteLine("\nUsing Do-While Loop:");
        index = 0;
        do
        {
            if (numbers[index] % 2 == 0)
            {
                Console.WriteLine($"{numbers[index]} is even.");
            }
            index++;
        } while (index < numbers.Count);

        // Foreach loop
        Console.WriteLine("\nUsing Foreach Loop:");
        foreach (var num in numbers)
        {
            Console.WriteLine($"Square of {num} is {num * num}");
        }

        // If-else condition
        Console.WriteLine("\nUsing If-Else Condition:");
        if (numbers[0] % 2 == 0)
        {
            Console.WriteLine($"{numbers[0]} is even.");
        }
        else
        {
            Console.WriteLine($"{numbers[0]} is odd.");
        }

        // Else-if chain
        Console.WriteLine("\nUsing Else-If Condition:");
        int testNumber = 5;
        if (testNumber < 5)
        {
            Console.WriteLine($"{testNumber} is less than 5.");
        }
        else if (testNumber == 5)
        {
            Console.WriteLine($"{testNumber} equals 5.");
        }
        else
        {
            Console.WriteLine($"{testNumber} is greater than 5.");
        }

        // Switch-case
        Console.WriteLine("\nUsing Switch-Case:");
        switch (testNumber)
        {
            case 1:
                Console.WriteLine("Number is 1.");
                break;
            case 5:
                Console.WriteLine("Number is 5.");
                break;
            default:
                Console.WriteLine("Number is something else.");
                break;
        }
    }
}

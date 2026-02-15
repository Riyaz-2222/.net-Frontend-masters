//Write for while foreach and switch statements
using System;
public class ControlFlow
{
    public static void RunControlFlowDemo(string[] args)
    {
        // For loop
        Console.WriteLine("For loop:");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(i);
        }

        // While loop
        Console.WriteLine("\nWhile loop:");
        int j = 0;
        while (j < 5)
        {
            Console.WriteLine(j);
            j++;
        }

        // Foreach loop
        Console.WriteLine("\nForeach loop:");
        int[] arr = { 1, 2, 3, 4, 5 };
        foreach (var num in arr)
        {
            Console.WriteLine(num);
        }

        // Switch statement
        Console.WriteLine("\nSwitch statement:");
        int dayOfWeek = 3;
        switch (dayOfWeek)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
            default:
                Console.WriteLine("Invalid day of the week");
                break;
        }
    }
}
// Write a code for exception handling in C#
using System;

public class ExceptionHandling
{
    public static void RunExceptionHandlingDemo(string[] args)
    {
        try
        {
            Console.WriteLine("Enter a number:");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"You entered: {num}");
            string name = "Riyaz";

            // Throw our own exception
            if (num < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(num), "Number must be non-negative.");
            }

            if (num == 0)
            {
                throw new DivideByZeroException("Number cannot be zero.");

            }

            if (name == null)
            {
                throw new NullReferenceException("Name cannot be null.");
            }

            if(name!="Riyaz")
            {
                throw new InvalidOperationException("Name must be Riyaz.");
            }

            
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Input was not in a correct format. Please enter a valid number.");
            Console.WriteLine($"Error details: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine($"Error details: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("This block will always execute, regardless of whether an exception was thrown or caught.");
        }
    }
}
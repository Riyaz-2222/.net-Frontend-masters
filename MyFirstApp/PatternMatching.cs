public class PatternMatching
{
    public static void RunPatternMatchingDemo(string[] args)
    {
        object obj = 42;
        // is is the keyword used for pattern matching in C#. It allows you to check if an object is of a certain type and, if so, to cast it to that type in a single expression. This can simplify code and improve readability when working with different types of objects.
        // Type pattern matching
        if (obj is int number && number > 40)
        {   
            //var newobj = (int)obj; // This is the traditional way of casting an object to a specific type. It checks if obj is of type int and then casts it to an int, storing the result in newobj. However, this approach can lead to runtime errors if obj is not actually an int.
            Console.WriteLine($"The number is: {number}");
        }
        else
        {
            Console.WriteLine("The object is not an integer.");
        }

        // Property pattern matching
        var person = new { Name = "Alice", Age = 30 };
        if (person is { Name: "Alice", Age: 30 })
        {
            Console.WriteLine("This is Alice, who is 30 years old.");
        }
        else
        {
            Console.WriteLine("This is not Alice or she is not 30 years old.");
        }

        // Positional pattern matching
        var point = (X: 3, Y: 4);
        if (point is (3, 4))
        {
            Console.WriteLine("The point is at (3, 4).");
        }
        else
        {
            Console.WriteLine("The point is not at (3, 4).");
        }

        // tuple pattern matching
        var tuple = (Name: "Bob", Age: 25);
        if (tuple is (Name: "Bob", Age: 25))
        {
            Console.WriteLine("This is Bob, who is 25 years old.");
        }
        else
        {
            Console.WriteLine("This is not Bob or he is not 25 years old.");
        }
    }
}
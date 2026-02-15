public class Operators
{
    public static void RunOperatorsDemo(string[] args)
    {
        // Arithmetic operators
        int a = 10;
        int b = 5;
        Console.WriteLine($"a + b = {a + b}"); // Addition
        Console.WriteLine($"a - b = {a - b}"); // Subtraction
        Console.WriteLine($"a * b = {a * b}"); // Multiplication
        Console.WriteLine($"a / b = {a / b}"); // Division
        Console.WriteLine($"a % b = {a % b}"); // Modulus

        // Comparison operators
        Console.WriteLine($"a == b: {a == b}"); // Equal to
        Console.WriteLine($"a != b: {a != b}"); // Not equal to
        Console.WriteLine($"a > b: {a > b}"); // Greater than
        Console.WriteLine($"a < b: {a < b}"); // Less than
        Console.WriteLine($"a >= b: {a >= b}"); // Greater than or equal to
        Console.WriteLine($"a <= b: {a <= b}"); // Less than or equal to

        // Logical operators
        bool x = true;
        bool y = false;
        Console.WriteLine($"x && y: {x && y}"); // Logical AND
        Console.WriteLine($"x || y: {x || y}"); // Logical OR
        Console.WriteLine($"!x: {!x}"); // Logical NOT

        // Assignment operators
        int c = 10;
        c += 5; // Equivalent to c = c + 5
        Console.WriteLine($"c after += 5: {c}");
        c -= 3; // Equivalent to c = c - 3
        Console.WriteLine($"c after -= 3: {c}");
        c *= 2; // Equivalent to c = c * 2
        Console.WriteLine($"c after *= 2: {c}");
        c /= 4; // Equivalent to c = c / 4
        Console.WriteLine($"c after /= 4: {c}");
    }
}
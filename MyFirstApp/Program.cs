using System.ComponentModel;

public class Person1
{
    public string Name { get; }
    public int Age { get;  }

    public Person1(string name, int age = 29)
    {
        Name = name;
        Age = age;
    }
}

internal class Program
{   

    enum Colors
    {
        Red,
        Green,
        Blue
    } // An enum is a value type that represents a set of named constants. It is defined using the enum keyword and can have underlying integral values. Enums are useful for representing a fixed set of related values, such as colors, days of the week, etc.

    public const int score = 100; // A constant variable that cannot be changed after it is assigned. const can only be assigned to a value type or a string
    private static void Main(string[] args)
    {
        Person1 p = new Person1("Riyaz", 30);

        int x=5;// Value type variable that holds the value directly in memory. It is stored on the stack and has a fixed size. Built-in types like int, float, bool, etc. are value types. have default values (e.g., 0 for int, false for bool) and cannot be null.


        // object obj = null;
        // Reference type variable that holds a reference to the actual data in memory. It is stored on the heap and can have a variable size. Examples of reference types include classes, arrays, and strings. They can be null, meaning they do not reference any object in memory.

        var y = 10;
        int a=1;
        int b=2;
        DateTime now = DateTime.UtcNow; // DateTime is a struct, which is a value type. It represents a specific point in time and has various properties and methods for manipulating dates and times.

        int[] arr = new int[3]; // Arrays are reference types in C#. They are objects that hold a fixed number of values of a specific type. When you create an array, it is allocated on the heap, and the variable holds a reference to that memory location. You can access and modify the elements of the array using the index.
        arr[0] = 1;
        arr[1] = 2; 
        arr[2] = 3;
        //int[] arr = [1,2,3];

        var personInfo =
        (
            Name : "John",
            Age : 30,
            City : "New York"
        ); // This is a tuple, which is a value type that can hold multiple values of different types. It is defined using parentheses and can have named elements for better readability. Tuples are useful for returning multiple values from a method or grouping related data together.
        
        string name = "hello"; // String is a reference type in C#. It represents a sequence of characters and is immutable, meaning it cannot be changed after it is created. When you assign a string variable, it holds a reference to the actual string data in memory.

        string s= "Riyaz \nKhan"; // \n is an escape sequence that represents a new line character. It is used to create a line break in a string.
        string s2 = @"Riyaz \nKhan"; // @ is a verbatim string literal that allows you to include escape sequences without needing to escape them. In this case, the \n will be treated as a literal backslash followed by the letter 'n', rather than a new line character.
        string s3 ="""     
        Riyaz
        Khan    
        !@#$%^^^^^{}"">?
        """; // This is a raw string literal, which allows you to include multiple lines of text without needing to escape special characters. It is defined using triple quotes and preserves the formatting of the text within the quotes.

        string s4 =$"Riyaz {personInfo.Name} is {personInfo.Age} years old and lives in {personInfo.City}"; // This is an interpolated string, which allows you to embed expressions within a string. It is defined using the $ symbol before the opening quote and uses curly braces to enclose the expressions that will be evaluated and included in the resulting string.

        Console.WriteLine(Add(a,b));
        Console.WriteLine("Hello, World!");
        Console.WriteLine(x);
        Console.WriteLine(y);
        Console.WriteLine(score);
        Console.WriteLine(Colors.Red);

        Strings1.RunStringDemo(args);
    }
    public static int Add(int a, int b)
    {
        return a + b;
    }

    public static int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    // params should always be the last parameter. Params allows you to pass a variable number of arguments to a method. It is defined using the params keyword followed by an array parameter. You can call the method with any number of arguments, and they will be treated as an array within the method.
    public static int Add(params int[] numbers)
    {
        return numbers.Sum();
    }
}

class TestClass
{
    public void TestMethod()
    {
        Console.WriteLine(Program.score);// Accessing the constant variable 'score' from the Program class.
    }
}

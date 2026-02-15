// wap for vlaue type and reference type   

using System;

public class Person
{
    public string Name { get; set; }
}
public class Types
{
    public static void RunTypesDemo(string[] args)
    {
        
        // Value types
        int a = 10; // int is a value type that represents a 32-bit signed integer.
        double b = 3.14; // double is a value type that represents a double-precision floating-point number.
        bool c = true; // bool is a value type that represents a boolean value (true or false).
        char d = 'A'; // char is a value type that represents a single Unicode character.

        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);
        Console.WriteLine(d);

        // Reference types
        string s = "Hello, World!"; // string is a reference type that represents a sequence of characters.
        object o = new object(); // object is the base class for all types in C#. It is a reference type that can hold any type of data.

        Console.WriteLine(s);
        Console.WriteLine(o);


        int? nullableInt = null; // Nullable types are value types that can also represent the null value. They are defined using the Nullable<T> generic struct or the shorthand syntax T?.
        Console.WriteLine(nullableInt.HasValue); // HasValue property indicates whether the nullable type has a value or is null.

        
        void ChangeName(Person? person)
        {
            if (person!=null)
            {
                person.Name = "new name";
            }
            
        } 
        Person person = new Person{ Name ="old name"};

        ChangeName(null);
    }
}
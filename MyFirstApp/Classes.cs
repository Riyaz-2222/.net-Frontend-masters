// classes
using System;
public class MyClass
{
    //Fields , we can access them using dot notation
    public string Name;

    // Properties, we can access them using dot notation. Properties are like fields but with get and set accessors that allow us to control how the value is accessed and modified. It uses abstraction to hide the implementation details and provide a simple interface for the users of the class.This is done for protecting the data

    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public string FullName => FirstName + " " + LastName;
    // or $"{FirstName} {LastName}"; // expression-bodied property that concatenates the FirstName and LastName properties to return the full name of the person.
     
    //Old way of writing properties using backing fields
    private int _age; // backing field for the Age property
    public int Age
    {
        get { return _age; } // get accessor returns the value of the backing field
        set { _age = value; } // set accessor assigns the value to the backing field
    }

    // Equals method is used to compare two objects for equality. By default, it compares the references of the objects, but we can override it to compare the values of the properties instead. In this example, we override the Equals method to compare the FirstName and LastName properties of two MyClass objects for equality.
    public override bool Equals(object? obj)
    {
        if(obj == null || GetType() != obj.GetType())
        {
            return false;
        }
        MyClass other = (MyClass)obj;
        
            return FirstName == other.FirstName && LastName == other.LastName;
        
    }



        public void MyMethod()
    {
        Console.WriteLine("Hello from MyMethod!");
    }
}
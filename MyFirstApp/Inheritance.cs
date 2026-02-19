using System;

// 1. BASE CLASS
public class Animal 
{
    // PUBLIC: Accessible from anywhere (Main, Dog, external classes)
    public string Name { get; set; }

    // PROTECTED: Accessible inside this class AND inside Child classes (Dog)
    // Hidden from the outside world (Main)
    protected int Age; 

    // PRIVATE: Accessible ONLY inside this class. Even Dog cannot see this.
    private string _dnaCode; 

    // CONSTRUCTOR: Forces us to set data when creating the object
    public Animal(string name, int age) 
    {
        Name = name;
        Age = age;
        _dnaCode = "ACGT-001"; // Internal logic only for Animal
    }

    // VIRTUAL: Gives permission for child classes to change this logic
    public virtual void Eat() 
    {
        Console.WriteLine($"{Name} (Animal) is munching on generic food.");
    }
    
    // Helper method to show private access
    public void ShowDna()
    {
        Console.WriteLine($"Secret DNA: {_dnaCode}");
    }
}

// 2. DERIVED CLASS
public class Dog : Animal 
{
    public string Breed { get; set; }

    // 'base' keyword passes name/age up to the Animal constructor
    public Dog(string name, int age, string breed) : base(name, age)
    {
        Breed = breed;
    }

    // OVERRIDE: We are changing the behavior of the parent method
    public override void Eat() 
    {
        // We can access 'Age' because it is PROTECTED
        if (Age < 2) 
        {
            Console.WriteLine($"{Name} is drinking milk (Puppy Diet).");
        }
        else 
        {
            // We can call the original parent logic using 'base.Eat()'
            base.Eat(); 
            Console.WriteLine($"...and {Name} is also eating a bone!");
        }
    }

    public void Bark() 
    {
        Console.WriteLine("Woof! Woof!");
        // Console.WriteLine(_dnaCode); // ERROR: Dog cannot access Private fields
    }
}

// 3. MAIN PROGRAM
// internal class Program
// {
//     static void Main(string[] args)
//     {
//         Dog myDog = new Dog("Buddy", 5, "Golden Retriever");

//         // Public Access
//         Console.WriteLine($"My dog is {myDog.Name}"); 
        
//         // Protected Access Check
//         // myDog.Age = 10; // ERROR: Main cannot touch Protected fields!

//         // Polymorphism in action (Runs the Dog's version of Eat)
//         myDog.Eat(); 
        
//         myDog.Bark();
//     }
// }
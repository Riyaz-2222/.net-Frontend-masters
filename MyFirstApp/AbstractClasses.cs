using System;

// 1. ABSTRACT CLASS (The Concept)
// We use the 'abstract' keyword here.
public abstract class Shape
{
    // A Normal Method (Shared logic)
    // All shapes can have a color, so we write this logic ONCE here.
    public void DisplayColor()
    {
        Console.WriteLine("This shape is Red.");
    }

    // 2. ABSTRACT METHOD (The Rule)
    // We know every shape has an Area, but the math is different for each one.
    // So, we create a "Rule" saying: "If you inherit from me, you MUST calculate Area."
    // Notice: There is NO body {}, just a semicolon ;
    public abstract void CalculateArea();
}

// 3. CHILD CLASS (The Real Object)
public class Square : Shape
{
    public int SideLength { get; set; }

    // We MUST use 'override' to complete the missing abstract method.
    public override void CalculateArea()
    {
        Console.WriteLine($"Area of Square: {SideLength * SideLength}");
    }
}


public enum EmployeePayementType
{
    Hourly,
    Salary
}

public class Employee
{
    public EmployeePayementType PaymentType{ get; set;}
}

public class EmployeePayCalculator
{
    public decimal CalculatorPay(Employee employee)
    {
        if(employee.PaymentType== EmployeePayementType.Hourly)
        {
            //do hourly calculation
            return 0M;
        }

        else if (employee.PaymentType == EmployeePayementType.Salary)
        {
            //do salary calculation
            return 0M;
        }
        return 0;
    }
}
// using System;

// namespace PolymorphismDemo
// {
//     public class Shape
//     {
//         public virtual int Calculate()
//         {
//             Console.WriteLine("This is a shape.");
//             return 0;
//         }
//     }

//     public class Circle : Shape
//     {
//         public double Radius { get; set; }

//         public Circle(double radius)
//         {
//             Radius = radius;
//         }

//         public override int Calculate()
//         {
//             Console.WriteLine("This is a circle.");
//             return (int)(Math.PI * Radius * Radius);
//         }
//     }

//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Shape shape = new Circle(5);
//             Console.WriteLine($"Area of the circle: {shape.Calculate()}");
//         }
//     }
// }


// Abstract Class Demonstration
// declare enum for employee type
using System;

enum EmployeeType
{
    Manager = 101,
    Developer,
    Designer,
}
// struct for employee details
struct Employee
{
    public int Id;
    public string Name;
}

interface IPayment
{
    public void Pay();
}

// abstract class
abstract class Person{
    public abstract void Work();
}
class Developer : Person, IPayment
{
    public void Pay()
    {
        Console.WriteLine("Salary Paid to Developer.");
    }

    public override void Work()
    {
        Console.WriteLine("Developer is coding.");
    }
}
// sealed class
public sealed class Company
{
    public void Display()
    {
        Console.WriteLine("This is a sealed class.");
    }
}
class Program
{
    public static void Main()
    {
        Employee emp1;
        emp1.Id = 1;
        emp1.Name = "John Doe";
        Console.WriteLine($"Employee ID: {emp1.Id}, Name: {emp1.Name}");

        // enum
        EmployeeType empType = EmployeeType.Developer;
        Console.WriteLine($"Employee Type: {empType}");

        // abstract class and interface
        Developer dev = new Developer();
        dev.Work();
        dev.Pay();  
        // sealed class
        Company company = new Company();
        company.Display();
        Console.WriteLine("Program Has Been Terminated.");
    }
}
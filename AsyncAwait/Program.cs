using System;
// Custom Attribute
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
class DeveloperAttribute : Attribute
{
    public string Name { get; }
    public string Version { get; set; }

    public DeveloperAttribute(string name, string version)
    {
        Name = name;
        Version = version;
    }
}

// Applying the custom attribute
[Developer("John Doe", "1.0")]
class StudentProgram
{
    public string Name { get; set; } = "";
    public int Marks { get; set; }

    public async Task GenerateReport()
    {
        Console.WriteLine("\nGenerating report for " + Name + "...");
        await Task.Delay(2000); // Simulate processing

        Console.WriteLine("Report generated successfully!");
        await Task.Delay(1000);

        Console.WriteLine("\n----- Student Report -----");
        Console.WriteLine($"Name   : {Name}");
        Console.WriteLine($"Marks  : {Marks}");
        Console.WriteLine($"Result : {(Marks >= 50 ? "Pass" : "Fail")}");
    }
}

class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("===== Student Report Generation =====");

        // Reading custom attribute information
        Type type = typeof(StudentProgram);

        DeveloperAttribute[] attributes =
            (DeveloperAttribute[])type.GetCustomAttributes(typeof(DeveloperAttribute), false);

        if (attributes.Length > 0)
        {
            Console.WriteLine($"Developer : {attributes[0].Name}");
            Console.WriteLine($"Version   : {attributes[0].Version}");
        }

        // Create Student object
        StudentProgram student = new StudentProgram();

        Console.Write("\nEnter Student Name: ");
        student.Name = Console.ReadLine() ?? "";

        Console.Write("Enter Student Marks: ");

        if (int.TryParse(Console.ReadLine(), out int marks))
        {
            student.Marks = marks;
        }
        else
        {
            Console.WriteLine("Invalid marks entered.");
            return;
        }

        // Generate report asynchronously
        await student.GenerateReport();

        Console.WriteLine("\nReport generation completed.");
    }
}
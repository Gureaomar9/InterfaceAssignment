using System;

class Program
{
    // Entry point of the console application.
    static void Main()
    {
        // Create an Employee instance and assign values to its properties.
        Employee employee = new Employee
        {
            Id = 1,
            FirstName = "Sample",
            LastName = "Student"
        };

        // Call SayName() on the Employee instance to display its details.
        employee.SayName();

        // Polymorphism: assign the Employee object to a variable typed as interface IQuittable.
        IQuittable quittable = employee;

        // Call Quit() through the IQuittable interface reference, invoking Employee.Quit() at runtime.
        quittable.Quit();

        // Wait for user input so the console window stays open when run directly.
        Console.ReadLine();
    }
}
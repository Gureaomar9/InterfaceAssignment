using System;

// Employee inherits from Person and implements the IQuittable interface.
public class Employee : Person, IQuittable
{
    // Unique identifier property for the employee.
    public int Id { get; set; }

    // Overrides Person.SayName() to include the employee's ID alongside their name.
    public override void SayName()
    {
        // Prints the employee ID and full name to the console.
        Console.WriteLine($"Employee #{Id}: {FirstName} {LastName}");
    }

    // Implements the Quit() method required by IQuittable.
    public void Quit()
    {
        // Outputs a confirmation message showing which employee quit.
        Console.WriteLine($"{FirstName} {LastName} (ID: {Id}) has quit.");
    }
}
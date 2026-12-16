using System;

// Base class representing a person with first and last name properties.
public class Person
{
    // Auto-implemented property that gets or sets the person's first name.
    public string FirstName { get; set; }

    // Auto-implemented property that gets or sets the person's last name.
    public string LastName { get; set; }

    // Virtual method that prints the full name; derived classes can override it.
    public virtual void SayName()
    {
        // Writes the formatted full name to the console.
        Console.WriteLine($"Name: {FirstName} {LastName}");
    }
}
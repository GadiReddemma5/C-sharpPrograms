using System;
using System.Collections.Generic;

// Abstract Base Class
abstract class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    protected Person(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void GetDetails()
    {
        Console.WriteLine($"Id: {Id}");
        Console.WriteLine($"Name: {Name}");
    }

    public abstract void PerformDuty();
}

// Doctor Class
class Doctor : Person
{
    public string Department { get; set; }
    public Doctor(int id, string name, string department)
        : base(id, name)
    {
        Department = department;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"Doctor {Name} is treating patients.");
    }
}

// Nurse Class
class Nurse : Person
{
    public string Department { get; set; }
    public Nurse(int id, string name, string department)
        : base(id, name)
    {
        Department = department;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"Nurse {Name} is assisting doctors.");
    }
}

// Patient Class
class Patient : Person
{
    // Encapsulation
    private string Disease;

    public Patient(int id, string name, string disease)
        : base(id, name)
    {
        Disease = disease;
    }

    public string GetDisease()
    {
        return Disease;
    }

    public override void PerformDuty()
    {
        Console.WriteLine($"Patient {Name} is receiving treatment.");
    }
}

// Main Class
class Program
{
    static void Main()
    {
        List<Person> hospitalPeople = new List<Person>()
        {
            new Doctor(101, "ReddyThulasi", "Cardiology"),
            new Nurse(102, "Tara", "Emergency"),
            new Patient(103, "Anu", "Fever")
        };

        foreach (Person person in hospitalPeople)
        {
            person.PerformDuty();
        }
    }
}